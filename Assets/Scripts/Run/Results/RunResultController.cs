using UnityEngine;
using UnityEngine.SceneManagement;
using RougeLite.Run;

/// <summary>Ends a run once, by death or by the last portal, and opens the result scene.</summary>
public class RunResultController : MonoBehaviour
{
    public static RunResultController Instance { get; private set; }

    [Header("Star Rating")]
    [SerializeField] private RunStarRatingCalculator starRatingCalculator = new RunStarRatingCalculator();

    [Header("Scene Flow")]
    [SerializeField] private string runResultSceneName = "RunResultScene";

    public bool IsRunFinished { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        RestoreGameplayState();

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public bool ShowLose(PlayerStats playerStats)
    {
        if (!RunResultRules.CanShowLose(IsRunFinished))
        {
            return true;
        }

        string summary = RunResultRules.BuildSummaryText(RunResultType.Lose, 0, playerStats, GetCurrentFloor());
        return TransitionToRunResultScene(RunResultType.Lose, 0, summary, playerStats);
    }

    public bool TryCompleteRunFromExitPortal()
    {
        if (IsRunFinished)
        {
            return true;
        }

        DungeonManager dungeonManager = FindAnyObjectByType<DungeonManager>();
        PlayerStats playerStats = FindAnyObjectByType<PlayerStats>();

        if (dungeonManager == null)
        {
            Debug.LogError("RunResultController: Cannot complete the run from the exit portal because DungeonManager was not found.", this);
            return false;
        }

        if (!RunResultRules.ShouldCompleteRunFromExitPortal(dungeonManager.currentFloor, dungeonManager.maxFloor))
        {
            Debug.LogWarning($"RunResultController: Exit portal completion was requested before the final floor. Current floor {dungeonManager.currentFloor}, max floor {dungeonManager.maxFloor}.", this);
            return false;
        }

        if (!RunResultRules.CanShowWin(IsRunFinished, playerStats))
        {
            Debug.Log("RunResultController: Ignoring exit portal completion because the player is dead or missing.", this);
            return false;
        }

        int stars = starRatingCalculator.CalculateStars(playerStats);
        string summary = RunResultRules.BuildSummaryText(RunResultType.Win, stars, playerStats, GetCurrentFloor());
        Debug.Log($"RunResultController: Completing run from exit portal on floor {dungeonManager.currentFloor}/{dungeonManager.maxFloor} with {stars} stars.", this);
        return TransitionToRunResultScene(RunResultType.Win, stars, summary, playerStats);
    }

    private static int GetCurrentFloor()
    {
        DungeonManager dungeonManager = FindAnyObjectByType<DungeonManager>();
        return dungeonManager != null ? dungeonManager.currentFloor : 0;
    }

    private void RestoreGameplayState()
    {
        GamePause.Clear();

        if (InputManager.Instance != null)
        {
            InputManager.Instance.DisableUIMap();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        IsRunFinished = false;
        RestoreGameplayState();
    }

    private bool TransitionToRunResultScene(RunResultType resultType, int stars, string summary, PlayerStats playerStats)
    {
        if (playerStats != null)
        {
            playerStats.ResetTransientState();
        }

        IsRunFinished = true;

        UiWindow.CloseAll();
        RestoreGameplayState();
        RunResultSession.SetResult(resultType, stars, summary);
        SaveSystem.ForgetShops();
        Debug.Log($"RunResultController: Loading result scene '{runResultSceneName}' with session resultType={resultType}, stars={stars}, hasSummary={!string.IsNullOrEmpty(summary)}.", this);
        SceneManager.LoadScene(runResultSceneName);
        return true;
    }
}
