using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The adaptive difficulty of one run. It watches the fight in each room, rates it when the room is cleared,
/// and chooses how hard the next rooms are.
/// </summary>
public sealed class AIDirector
{
    private const float AssistEnterScore = 30f;
    private const float AssistExitScore = 45f;
    private const float ChallengeEnterScore = 65f;
    private const float ChallengeExitScore = 55f;
    private const float AssistHealthRatio = 0.25f;
    private const float AssistDamageRatio = 0.5f;
    private const float ScoreWithoutRoom = 50f;

    private readonly List<DdaDecision> decisions = new List<DdaDecision>();

    private PlayerStats player;
    private float roomStartTime;
    private float lastScore = ScoreWithoutRoom;
    private EnemyStrength floor = EnemyStrength.Normal;

    /// <summary>The director of the current run. Outside a run it is the one of the last run.</summary>
    public static AIDirector Current { get; private set; } = new AIDirector();

    public DdaDifficultyProfile Profile { get; private set; } = DdaDifficultyProfile.Balanced("No room cleared yet.");

    /// <summary>The difficulty and the strength of the current floor together.</summary>
    public DdaRuntimeModifiers Modifiers => Profile.Modifiers.OnFloor(floor);

    /// <summary>The fight that is going on, or null between fights.</summary>
    public RoomRecord Room { get; private set; }

    public IReadOnlyList<DdaDecision> Decisions => decisions;

    /// <summary>Forgets the last run.</summary>
    public static void StartRun()
    {
        Current = new AIDirector();
    }

    /// <summary>From now on enemies have the strength of this floor.</summary>
    public void BeginFloor(EnemyStrength strength)
    {
        floor = strength;
    }

    public void BeginRoom(string roomName, bool isBossRoom, PlayerStats fighter)
    {
        player = fighter;
        roomStartTime = Time.time;
        Room = new RoomRecord { RoomName = roomName, IsBossRoom = isBossRoom };
    }

    public void EndRoom()
    {
        UpdateRoom();
        Judge(Room);
        Room = null;
    }

    public void RecordDamageTaken(float damage)
    {
        if (Room != null)
        {
            Room.DamageTaken += damage;
            Room.HitsTaken++;
        }
    }

    public void RecordKill()
    {
        if (Room != null)
        {
            Room.Kills++;
        }
    }

    /// <summary>The score of the fight so far, or of the last one.</summary>
    public float CurrentScore()
    {
        if (Room == null)
        {
            return lastScore;
        }

        UpdateRoom();
        return DdaScoreCalculator.Calculate(Room);
    }

    /// <summary>Chooses the difficulty of the next rooms from how this one went.</summary>
    public void Judge(RoomRecord room)
    {
        DdaProfileType previous = Profile.Type;
        lastScore = DdaScoreCalculator.Calculate(room);
        Profile = ChooseProfile(room, lastScore, previous);
        decisions.Add(new DdaDecision(DateTime.Now, previous, Profile.Type, Profile.Reason));
    }

    /// <summary>Makes a new enemy fit the current difficulty and floor.</summary>
    public void Adapt(GameObject enemy)
    {
        foreach (IDdaAdaptiveEnemy part in enemy.GetComponentsInChildren<IDdaAdaptiveEnemy>(true))
        {
            part.InitializeDda(Modifiers);
        }
    }

    private void UpdateRoom()
    {
        Room.Seconds = Time.time - roomStartTime;
        Room.PlayerHealth = player.CurrentHealth;
        Room.PlayerMaxHealth = player.MaxHealth;
    }

    // Leaving a level needs a clearer result than staying in it, so the difficulty does not flip after every room.
    private static DdaDifficultyProfile ChooseProfile(RoomRecord room, float score, DdaProfileType previous)
    {
        float healthRatio = Mathf.Clamp01(room.PlayerHealth / room.PlayerMaxHealth);
        float damageRatio = Mathf.Clamp01(room.DamageTaken / room.PlayerMaxHealth);
        string details = FormattableString.Invariant(
            $"score={score:0.#}, health={healthRatio * 100f:0}%, damage taken={damageRatio * 100f:0}%, hits={room.HitsTaken}.");

        if (healthRatio <= AssistHealthRatio || damageRatio >= AssistDamageRatio)
        {
            return DdaDifficultyProfile.Assist($"Player is in danger: {details}");
        }

        if (score <= AssistEnterScore || (previous == DdaProfileType.Assist && score < AssistExitScore))
        {
            return DdaDifficultyProfile.Assist($"Low score: {details}");
        }

        if (score >= ChallengeEnterScore || (previous == DdaProfileType.Challenge && score >= ChallengeExitScore))
        {
            return DdaDifficultyProfile.Challenge($"High score: {details}");
        }

        return DdaDifficultyProfile.Balanced($"Normal score: {details}");
    }
}
