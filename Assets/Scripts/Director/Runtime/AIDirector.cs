using UnityEngine;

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

    private DdaDifficultyProfile currentProfile = StartingProfile();
    private float nextGraphSampleTime;

    public float CurrentIntensity => currentIntensity;
    public IntensityBand CurrentBand => currentBand;
    public DdaProfileType CurrentProfileType => currentProfile.Type;
    public string LastDecisionReason => currentProfile.Reason;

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

    public void ResetDirector()
    {
        currentProfile = StartingProfile();
        currentIntensity = 0f;
        currentBand = IntensityBand.Low;
    }

    private static DdaDifficultyProfile StartingProfile() => DdaDifficultyProfile.Balanced("No room cleared yet.");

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
        if (CurrentProfileType == DdaProfileType.Assist) diffValue = 25f;
        else if (CurrentProfileType == DdaProfileType.Challenge) diffValue = 75f;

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

    /// <summary>Chooses the difficulty of the next rooms from how the last one went.</summary>
    public void OnRoomCleared(DdaTelemetryService.RoomTelemetrySample sample)
    {
        DdaProfileType previousType = CurrentProfileType;
        currentProfile = ChooseProfile(sample, previousType);
        Debug.Log($"[DDA] {previousType} -> {CurrentProfileType}: {currentProfile.Reason}");

        DdaTelemetryService telemetry = DdaTelemetryService.Instance;
        if (telemetry != null)
        {
            telemetry.RecordDecision(previousType.ToString(), CurrentProfileType.ToString(), currentProfile.Reason);
            telemetry.UpdateRuntimeModifiers(currentProfile.Modifiers);
        }
    }

    // Leaving a level needs a clearer result than staying in it, so the difficulty does not flip after every room.
    private DdaDifficultyProfile ChooseProfile(DdaTelemetryService.RoomTelemetrySample sample, DdaProfileType previousType)
    {
        float maxHp = Mathf.Max(1f, sample.playerMaxHp);
        float hpRatio = Mathf.Clamp01(sample.playerHpEnd / maxHp);
        float damageRatio = Mathf.Clamp01(sample.damageTaken / maxHp);
        float score = sample.score;
        string details = $"score={score:0.#}, hp={hpRatio:P0}, damage taken={damageRatio:P0}, hits={sample.hitsTaken}.";

        if (hpRatio <= lowHpAssistRatio || damageRatio >= highDamageAssistRatio)
        {
            return DdaDifficultyProfile.Assist($"Player is in danger: {details}");
        }

        if (score <= assistEnterScore || (previousType == DdaProfileType.Assist && score < assistExitScore))
        {
            return DdaDifficultyProfile.Assist($"Low score: {details}");
        }

        if (score >= challengeEnterScore || (previousType == DdaProfileType.Challenge && score >= challengeExitScore))
        {
            return DdaDifficultyProfile.Challenge($"High score: {details}");
        }

        return DdaDifficultyProfile.Balanced($"Normal score: {details}");
    }

    public void RecordDamageTaken(float damage)
    {
        AddIntensity(damage * 1.5f);
        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.RecordDamageTaken(damage);
        }
    }

    public void RecordDamageDealt(float damage)
    {
        AddIntensity(damage * 0.5f);
        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.RecordDamageDealt(damage);
        }
    }

    public void RecordEnemyKill()
    {
        AddIntensity(5f);
        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.RecordEnemyKilled();
        }
    }
}
