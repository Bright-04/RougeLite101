using UnityEngine;
using UnityEngine.SceneManagement;
using RougeLite.Run;

public class RunResultController : MonoBehaviour
{
    public static RunResultController Instance { get; private set; }

    [Header("UI")]
    [SerializeField] public EndGameResultUI resultUI;

    [Header("Star Rating")]
    [SerializeField] private RunStarRatingCalculator starRatingCalculator = new RunStarRatingCalculator();

    [Header("Scene Flow")]
    [SerializeField] private string hubSceneName = "GameHome";
    [SerializeField] private string runResultSceneName = "RunResultScene";
    [SerializeField] private Vector3 hubSpawnPosition = new Vector3(0f, 0f, 0f);

    public bool IsResultActive { get; private set; }
    public bool IsRunFinished { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        if (resultUI == null)
        {
            resultUI = GetComponentInChildren<EndGameResultUI>(true);
        }

        ResetViewState();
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

    public void OnRestartPressed()
    {
        ReturnToHub();
    }

    public void OnNextPressed()
    {
        ReturnToHub();
    }

    public void OnClosePressed()
    {
        ReturnToHub();
    }

    private void ReturnToHub()
    {
        // UI reset, scene flow, and persistence orchestration stay here.
        ResetViewState();
        RestoreGameplayState();
        AutoSaveManager.TrySaveActiveSceneState();
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = hubSpawnPosition;

            PlayerStats playerStats = player.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.RestoreForHub();
            }
        }
        SceneManager.LoadScene(hubSceneName);
    }

    private void RestoreGameplayState()
    {
        GamePause.Clear();

        if (InputManager.Instance != null)
        {
            InputManager.Instance.DisableUIMap();
        }
    }

    private void ResetViewState()
    {
        IsResultActive = false;
        IsRunFinished = false;

        if (resultUI != null)
        {
            resultUI.HideInstant();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetViewState();
        RestoreGameplayState();
    }

    private bool TransitionToRunResultScene(RunResultType resultType, int stars, string summary, PlayerStats playerStats)
    {
        if (playerStats != null)
        {
            playerStats.ResetTransientState();
        }

        IsRunFinished = true;
        IsResultActive = true;

        PauseMenu pauseMenu = FindAnyObjectByType<PauseMenu>(FindObjectsInactive.Include);
        if (pauseMenu != null)
        {
            pauseMenu.HideForSystemOverlay();
        }

        RestoreGameplayState();
        RunResultSession.SetResult(resultType, stars, summary);
        Debug.Log($"RunResultController: Loading result scene '{runResultSceneName}' with session resultType={resultType}, stars={stars}, hasSummary={!string.IsNullOrEmpty(summary)}.", this);
        SceneManager.LoadScene(runResultSceneName);
        return true;
    }
}
