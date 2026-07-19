using System.Collections.Generic;
using UnityEngine;

public sealed class DdaTelemetryService : MonoBehaviour
{
    [System.Serializable]
    public sealed class RoomTelemetrySample
    {
        public int roomInstanceId;
        public string roomName;
        public bool isBossRoom;
        public float startTime;
        public float clearTime;
        public float playerHpStart;
        public float playerHpEnd;
        public float playerMaxHp;
        public float damageTaken;
        public float damageDealt;
        public int enemiesKilled;
        public int hitsTaken;
        public float score;
    }

    [System.Serializable]
    public struct DdaDecision
    {
        public string timestamp;
        public string prevDifficulty;
        public string newDifficulty;
        public string reason;
    }

    [System.Serializable]
    public struct DdaGraphPoint
    {
        public float timestamp;
        public float performanceScore;
        public float difficultyLevel;
    }

    private static DdaTelemetryService _instance;

    public static DdaTelemetryService Instance
    {
        get
        {
            if (!Application.isPlaying)
            {
                return null;
            }

            if (_instance == null)
            {
                var serviceObject = new GameObject("DdaTelemetryService");
                _instance = serviceObject.AddComponent<DdaTelemetryService>();
            }

            return _instance;
        }
    }

    [Header("Debug")]
    [SerializeField] private bool enableDdaDebug = true;
    [SerializeField] private bool persistAcrossScenes = true;

    [Header("Scoring")]
    [SerializeField] private DdaScoreCalculator scoreCalculator = new DdaScoreCalculator();

    [Header("Active State Storage")]
    public DdaRuntimeModifiers currentModifiers = new DdaRuntimeModifiers();
    public List<DdaDecision> decisionHistory = new List<DdaDecision>();
    public List<DdaGraphPoint> graphPoints = new List<DdaGraphPoint>();

    [Header("Current Telemetry")]
    [SerializeField] private RoomTelemetrySample activeRoom;
    [SerializeField] private RoomTelemetrySample lastCompletedRoom;

    public RoomTelemetrySample ActiveRoom => activeRoom;
    public RoomTelemetrySample LastCompletedRoom => lastCompletedRoom;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        if (persistAcrossScenes)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    // --- Passive Push APIs ---

    public void RecordSnapshot(float performanceScore, float difficultyLevel)
    {
        DdaGraphPoint pt = new DdaGraphPoint
        {
            timestamp = Time.time,
            performanceScore = performanceScore,
            difficultyLevel = difficultyLevel
        };
        graphPoints.Add(pt);
        if (graphPoints.Count > 120)
        {
            graphPoints.RemoveAt(0);
        }
    }

    public void RecordDecision(string prevDifficulty, string newDifficulty, string reason)
    {
        DdaDecision dec = new DdaDecision
        {
            timestamp = System.DateTime.Now.ToString("HH:mm:ss"),
            prevDifficulty = prevDifficulty,
            newDifficulty = newDifficulty,
            reason = reason
        };
        decisionHistory.Add(dec);
        if (decisionHistory.Count > 20)
        {
            decisionHistory.RemoveAt(0);
        }
    }

    public void UpdateRuntimeModifiers(DdaRuntimeModifiers modifiers)
    {
        currentModifiers = modifiers;
    }

    public void ResetTelemetry()
    {
        decisionHistory.Clear();
        graphPoints.Clear();
        activeRoom = null;
        lastCompletedRoom = null;
        currentModifiers = new DdaRuntimeModifiers();
        if (AIDirector.Instance != null)
        {
            AIDirector.Instance.ResetDirector();
        }
    }

    public float GetRealtimeScore()
    {
        if (activeRoom != null)
        {
            UpdateActiveRoom();
            return activeRoom.score;
        }

        return lastCompletedRoom != null ? lastCompletedRoom.score : 50f;
    }

    private void UpdateActiveRoom()
    {
        PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();
        if (playerStats != null)
        {
            activeRoom.playerHpEnd = playerStats.CurrentHealth;
            activeRoom.playerMaxHp = Mathf.Max(1f, playerStats.MaxHealth);
        }

        activeRoom.clearTime = Mathf.Max(0f, Time.time - activeRoom.startTime);
        activeRoom.score = scoreCalculator.Calculate(activeRoom);
    }

    // --- Gameplay Telemetry Recording Hooks ---

    public void BeginRoom(RoomTemplate roomTemplate)
    {
        if (roomTemplate == null)
        {
            return;
        }

        int roomInstanceId = roomTemplate.GetInstanceID();
        if (activeRoom != null && activeRoom.roomInstanceId == roomInstanceId)
        {
            return;
        }

        PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();
        float currentHp = playerStats != null ? playerStats.CurrentHealth : 0f;
        float maxHp = playerStats != null ? Mathf.Max(1f, playerStats.MaxHealth) : 1f;

        activeRoom = new RoomTelemetrySample
        {
            roomInstanceId = roomInstanceId,
            roomName = roomTemplate.gameObject.name,
            isBossRoom = roomTemplate.isBossRoom,
            startTime = Time.time,
            clearTime = 0f,
            playerHpStart = currentHp,
            playerHpEnd = currentHp,
            playerMaxHp = maxHp,
            damageTaken = 0f,
            damageDealt = 0f,
            enemiesKilled = 0,
            hitsTaken = 0,
            score = 0f
        };

        Log($"[DDA Telemetry] RoomStart room={activeRoom.roomName}");
    }

    public void EndRoom(RoomTemplate roomTemplate)
    {
        if (roomTemplate == null || activeRoom == null)
        {
            return;
        }

        if (activeRoom.roomInstanceId != roomTemplate.GetInstanceID())
        {
            return;
        }

        UpdateActiveRoom();
        lastCompletedRoom = activeRoom;

        Log($"[DDA Telemetry] RoomClear room={activeRoom.roomName} score={activeRoom.score:0.##}");

        // Notify AI Director to calculate modifiers
        if (AIDirector.Instance != null)
        {
            AIDirector.Instance.OnRoomCleared(lastCompletedRoom);
        }

        activeRoom = null;
    }

    public void RecordDamageTaken(float actualDamage)
    {
        if (activeRoom == null || actualDamage <= 0f)
        {
            return;
        }

        activeRoom.damageTaken += actualDamage;
        activeRoom.hitsTaken += 1;
    }

    public void RecordDamageDealt(float actualDamage)
    {
        if (activeRoom == null || actualDamage <= 0f)
        {
            return;
        }

        activeRoom.damageDealt += actualDamage;
    }

    public void RecordEnemyKilled()
    {
        if (activeRoom == null)
        {
            return;
        }

        activeRoom.enemiesKilled += 1;
    }

    public int ScaleSpawnTotal(int baseTotal, bool isBossRoom)
    {
        if (isBossRoom || baseTotal <= 0)
        {
            return baseTotal;
        }

        return Mathf.Max(1, Mathf.RoundToInt(baseTotal * currentModifiers.SpawnMultiplier));
    }

    public void ApplyCurrentProfileToEnemy(GameObject enemyRoot)
    {
        if (enemyRoot == null)
        {
            return;
        }

        IDdaAdaptiveEnemy[] adaptiveEnemies = enemyRoot.GetComponentsInChildren<IDdaAdaptiveEnemy>(true);
        foreach (IDdaAdaptiveEnemy adaptiveEnemy in adaptiveEnemies)
        {
            adaptiveEnemy.InitializeDda(currentModifiers);
        }
    }

    private void Log(string message)
    {
        if (enableDdaDebug)
        {
            Debug.Log(message, this);
        }
    }
}
