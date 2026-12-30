using UnityEngine;

/// <summary>Rates how well the player did in a room, from 0 (struggling) to 100 (perfect).</summary>
public static class DdaScoreCalculator
{
    // The weights add up to 1.
    private const float HealthWeight = 0.35f;
    private const float DamageWeight = 0.40f;
    private const float HitsWeight = 0.20f;
    private const float TimeWeight = 0.04f;
    private const float KillsWeight = 0.01f;

    private static readonly Limits NormalRoom = new Limits(bestSeconds: 20f, worstSeconds: 75f, worstHits: 6f, bestKills: 4f);
    private static readonly Limits BossRoom = new Limits(bestSeconds: 45f, worstSeconds: 150f, worstHits: 10f, bestKills: 1f);

    public static float Calculate(RoomRecord room)
    {
        Limits limits = room.IsBossRoom ? BossRoom : NormalRoom;

        return 100f * Mathf.Clamp01(
            HealthWeight * Mathf.Clamp01(room.PlayerHealth / room.PlayerMaxHealth) +
            DamageWeight * (1f - Mathf.Clamp01(room.DamageTaken / room.PlayerMaxHealth)) +
            HitsWeight * (1f - Mathf.Clamp01(room.HitsTaken / limits.WorstHits)) +
            TimeWeight * Mathf.InverseLerp(limits.WorstSeconds, limits.BestSeconds, room.Seconds) +
            KillsWeight * Mathf.Clamp01(room.Kills / limits.BestKills));
    }

    /// <summary>The values that give the best or the worst rating.</summary>
    private readonly struct Limits
    {
        public readonly float BestSeconds;
        public readonly float WorstSeconds;
        public readonly float WorstHits;
        public readonly float BestKills;

        public Limits(float bestSeconds, float worstSeconds, float worstHits, float bestKills)
        {
            BestSeconds = bestSeconds;
            WorstSeconds = worstSeconds;
            WorstHits = worstHits;
            BestKills = bestKills;
        }
    }
}
