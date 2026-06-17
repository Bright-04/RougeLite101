using UnityEngine;
using RougeLite.Director;

public enum IntensityBand
{
    Low,
    Mid,
    High
}

public class AIDirector : MonoBehaviour
{
    private static AIDirector _instance;
    public static AIDirector Instance
    {
        get
        {
            if (!Application.isPlaying) return null;
            if (_instance == null)
            {
                var go = new GameObject("AIDirector_AutoSpawn");
                _instance = go.AddComponent<AIDirector>();
            }
            return _instance;
        }
    }

    [Header("Intensity Scores")]
    [SerializeField] private float currentIntensity = 0f;
    [SerializeField] private IntensityBand currentBand = IntensityBand.Low;

    [Header("Hysteresis Thresholds")]
    [SerializeField] private float lowToMidThreshold = 35f;
    [SerializeField] private float midToLowThreshold = 25f;
    [SerializeField] private float midToHighThreshold = 75f;
    [SerializeField] private float highToMidThreshold = 65f;

    [Header("Decay settings")]
    [SerializeField] private float intensityDecayRate = 2f; // Intensity decays over time if nothing happens

    [Header("DDA Thresholds")]
    [SerializeField] private float assistEnterScore = 30f;
    [SerializeField] private float assistExitScore = 45f;
    [SerializeField] private float challengeEnterScore = 65f;
    [SerializeField] private float challengeExitScore = 55f;
    [SerializeField] private float lowHpAssistRatio = 0.25f;
    [SerializeField] private float highDamageAssistRatio = 0.50f;
    [SerializeField] private float challengeMinHpRatio = 0.10f;
    [SerializeField] private float challengeMaxDamageRatio = 0.50f;
    [SerializeField] private float challengeMinClearTimeScore = 0.20f;

    private RuntimeCombatData combatData;
    private DdaDifficultyProfile currentProfile;
    private DdaProfileType currentProfileType = DdaProfileType.Balanced;
    private float nextGraphSampleTime;

    public float CurrentIntensity => currentIntensity;
    public IntensityBand CurrentBand => currentBand;
    public DdaProfileType CurrentProfileType => currentProfileType;
    public string LastDecisionReason => currentProfile != null ? currentProfile.reason : "Default profile.";

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        ResetDirector();
    }

    public void ResetDirector()
    {
        combatData = new RuntimeCombatData();
        currentProfile = DdaDifficultyProfile.Balanced();
        currentProfileType = DdaProfileType.Balanced;
        currentIntensity = 0f;
        currentBand = IntensityBand.Low;

        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.UpdateRuntimeModifiers(CalculateModifiers(currentProfile));
        }
    }

    private void Update()
    {
        // 1. Decay intensity naturally
        if (currentIntensity > 0)
        {
            currentIntensity -= intensityDecayRate * Time.deltaTime;
            currentIntensity = Mathf.Max(0, currentIntensity);
        }

        // 2. Evaluate Band Shifts
        EvaluateBands();

        // 3. Rolling 1-second graph sampler
        if (Time.time >= nextGraphSampleTime)
        {
            nextGraphSampleTime = Time.time + 1.0f;
            PushGraphSnapshot();
        }
    }

    private void PushGraphSnapshot()
    {
        if (DdaTelemetryService.Instance == null) return;

        float performance = DdaTelemetryService.Instance.GetRealtimeScore();

        float diffValue = 50f;
        if (currentProfileType == DdaProfileType.Assist) diffValue = 25f;
        else if (currentProfileType == DdaProfileType.Challenge) diffValue = 75f;

        DdaTelemetryService.Instance.RecordSnapshot(performance, diffValue);
    }

    public void AddIntensity(float amount)
    {
        currentIntensity += amount;
        currentIntensity = Mathf.Clamp(currentIntensity, 0f, 100f);
    }

    private void EvaluateBands()
    {
        switch (currentBand)
        {
            case IntensityBand.Low:
                if (currentIntensity >= lowToMidThreshold)
                {
                    ChangeBand(IntensityBand.Mid);
                }
                break;

            case IntensityBand.Mid:
                if (currentIntensity <= midToLowThreshold)
                {
                    ChangeBand(IntensityBand.Low);
                }
                else if (currentIntensity >= midToHighThreshold)
                {
                    ChangeBand(IntensityBand.High);
                }
                break;

            case IntensityBand.High:
                if (currentIntensity <= highToMidThreshold)
                {
                    ChangeBand(IntensityBand.Mid);
                }
                break;
        }
    }

    private void ChangeBand(IntensityBand newBand)
    {
        if (currentBand == newBand) return;
        currentBand = newBand;
        Debug.Log($"<color=orange>[AI Director]</color> Intensity Band shifted to: {currentBand}");
    }

    public void OnRoomCleared(DdaTelemetryService.RoomTelemetrySample sample, DdaScoreCalculator.ScoreBreakdown breakdown)
    {
        DdaDifficultyProfile nextProfile = ResolveProfile(sample, breakdown);
        DdaRuntimeModifiers modifiers = CalculateModifiers(nextProfile);

        string prevDifficulty = currentProfileType.ToString();
        string newDifficulty = nextProfile.profileType.ToString();

        // Log results of difficulty calculations for console output
        Debug.Log($"[DDA] ProfileResolved: {nextProfile.profileName} prev={prevDifficulty} next={newDifficulty} score={sample.score:F1} reason={nextProfile.reason}");
        Debug.Log($"[DDA] Computed Modifiers: Spawn={modifiers.SpawnMultiplier:F2}, Health={modifiers.HealthMultiplier:F2}, Damage={modifiers.DamageMultiplier:F2}, Speed={modifiers.SpeedMultiplier:F2}");

        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.RecordDecision(prevDifficulty, newDifficulty, nextProfile.reason);
            DdaTelemetryService.Instance.UpdateRuntimeModifiers(modifiers);
        }

        currentProfile = nextProfile;
        currentProfileType = nextProfile.profileType;
    }

    private DdaRuntimeModifiers CalculateModifiers(DdaDifficultyProfile profile)
    {
        float spawnMult = 1f;
        float healthMult = 1f;

        if (profile.profileType == DdaProfileType.Assist)
        {
            spawnMult = 0.5f;
            healthMult = 0.5f;
        }
        else if (profile.profileType == DdaProfileType.Challenge)
        {
            spawnMult = 1.5f;
            healthMult = 1.5f;
        }

        return new DdaRuntimeModifiers(
            spawnMult,
            healthMult,
            profile.damageMultiplier,
            profile.chaseSpeedMultiplier
        );
    }

    private DdaDifficultyProfile ResolveProfile(
        DdaTelemetryService.RoomTelemetrySample sample,
        DdaScoreCalculator.ScoreBreakdown breakdown)
    {
        if (sample == null)
        {
            return DdaDifficultyProfile.Balanced();
        }

        float maxHp = Mathf.Max(1f, sample.playerMaxHp);
        float hpRatio = Mathf.Clamp01(sample.playerHpEnd / maxHp);
        float damageRatio = Mathf.Clamp01(sample.damageTaken / maxHp);
        float score = breakdown.finalScore;
        DdaProfileType previousProfile = currentProfileType;

        bool hardAssist =
            hpRatio <= lowHpAssistRatio ||
            damageRatio >= highDamageAssistRatio ||
            breakdown.tier == DdaDifficultyTier.Recovery;
        bool scoreAssist =
            score <= assistEnterScore ||
            (previousProfile == DdaProfileType.Assist && score < assistExitScore);
        bool challengeReady =
            score >= challengeEnterScore &&
            hpRatio >= challengeMinHpRatio &&
            damageRatio <= challengeMaxDamageRatio;
        bool keepChallenge =
            previousProfile == DdaProfileType.Challenge &&
            score >= challengeExitScore &&
            hpRatio >= challengeMinHpRatio &&
            damageRatio <= challengeMaxDamageRatio;

        if (hardAssist || scoreAssist)
        {
            string reason = hardAssist
                ? $"High pressure: hpRatio={hpRatio:0.##}, damageRatio={damageRatio:0.##}, hits={sample.hitsTaken}."
                : $"Performance score below Assist band with hysteresis: score={score:0.##}, previous={previousProfile}.";
            return DdaDifficultyProfile.Assist(reason, score);
        }

        if (challengeReady || keepChallenge)
        {
            string reason = challengeReady
                ? $"Strong clear: high HP, low damage taken, fast clear, kills={sample.enemiesKilled}."
                : $"Maintaining Challenge via hysteresis: score={score:0.##}, previous={previousProfile}.";
            return DdaDifficultyProfile.Challenge(reason, score);
        }

        return DdaDifficultyProfile.Balanced(
            $"Performance stayed in target band: score={score:0.##}, hpRatio={hpRatio:0.##}, damageRatio={damageRatio:0.##}.",
            score);
    }

    public void RecordDamageTaken(float damage)
    {
        combatData.damageTakenInLastXSeconds += damage;
        AddIntensity(damage * 1.5f);
        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.RecordDamageTaken(damage);
        }
    }

    public void RecordDamageDealt(float damage)
    {
        combatData.damageDealtInLastXSeconds += damage;
        AddIntensity(damage * 0.5f);
        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.RecordDamageDealt(damage);
        }
    }

    public void RecordEnemyKill()
    {
        combatData.enemiesKilledRecently += 1;
        AddIntensity(5f);
        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.RecordEnemyKilled();
        }
    }
}
