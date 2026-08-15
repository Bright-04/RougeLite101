using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Creates the floors of a run, one after the other.</summary>
public class DungeonManager : MonoBehaviour
{
    [Header("Floors")]
    public int currentFloor = 1;
    [Tooltip("Every floor with this distance is a boss floor. The floor after it starts the next theme.")]
    [Min(2)] public int bossEveryXFloor = 5;
    public int maxFloor = 15;
    [Tooltip("The last theme is used again when there are more floors than themes.")]
    [SerializeField] private ThemeSO[] themes;

    [Header("Scene")]
    [SerializeField] private FloorPainter painter;
    [SerializeField] private Transform roomsParent;

    [Header("Debug")]
    [Tooltip("0 gives a new dungeon every time. Any other number always gives the same one.")]
    [SerializeField] private int seed;

    private BossEncounterController bossEncounterController;

    public bool IsCurrentFloorBossFloor => currentFloor > 0 && currentFloor % bossEveryXFloor == 0;

    public FloorPlan Plan { get; private set; }

    private int FloorOfTheme => (currentFloor - 1) % bossEveryXFloor;

    private void Awake()
    {
        bossEncounterController = GetComponent<BossEncounterController>();
    }

    private void Start()
    {
        if (seed == 0)
        {
            seed = Random.Range(1, int.MaxValue);
        }

        // A new run starts here. Resetting now, not on death, keeps the history exportable after a loss.
        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.ResetTelemetry();
        }

        GenerateFloor();
    }

    private void OnDestroy()
    {
        FloorNavigation.Current = null;
    }

    public void LoadNextFloor()
    {
        if (RunResultController.Instance != null && RunResultController.Instance.IsRunFinished)
        {
            Debug.Log("DungeonManager: Ignoring next floor request because the run is already finished.");
            return;
        }

        currentFloor++;
        if (currentFloor > maxFloor)
        {
            SceneManager.LoadScene("GameHome");
            return;
        }

        GenerateFloor();
    }

    public void GenerateFloor()
    {
        if (bossEncounterController != null)
        {
            bossEncounterController.ResetEncounter();
        }

        ClearFloor();

        ThemeSO theme = themes[Mathf.Min((currentFloor - 1) / bossEveryXFloor, themes.Length - 1)];
        Plan = FloorPlanner.Plan(SettingsFor(theme), unchecked(seed + currentFloor * 7919));
        Debug.Log($"DungeonManager: floor {currentFloor} of {theme.themeName}, seed {seed}.");

        FloorGrid grid = new FloorGrid(Plan);
        FloorNavigation.Current = new FloorNavigation(grid);
        painter.Paint(Plan, grid, theme.art);

        System.Random random = new System.Random(Plan.Seed);
        foreach (RoomPlan room in Plan.Rooms)
        {
            CreateRoom(room, grid, theme, random);
        }

        PlacePlayer(FloorGrid.CenterOf(Plan.Start.Center));
    }

    private FloorSettings SettingsFor(ThemeSO theme)
    {
        return new FloorSettings
        {
            IsBossFloor = IsCurrentFloorBossFloor,
            Fights = theme.fightsPerFloor[Mathf.Min(FloorOfTheme, theme.fightsPerFloor.Length - 1)],
            ObstacleSizes = theme.art.ObstacleSizes,
            PillarSize = theme.art.PillarSize
        };
    }

    private void CreateRoom(RoomPlan plan, FloorGrid grid, ThemeSO theme, System.Random random)
    {
        GameObject instance = new GameObject($"{plan.Type} {plan.Depth}");
        instance.transform.SetParent(roomsParent, false);

        switch (plan.Type)
        {
            case RoomType.Fight:
            case RoomType.Boss:
                List<RoomDoor> doors = plan.Doors
                    .Select(door => RoomDoor.Create(door, theme.art.Door, instance.transform))
                    .ToList();
                instance.AddComponent<DungeonRoom>().Init(plan, grid, ChooseEnemies(plan, theme, random), doors, new System.Random(random.Next()));
                break;
            case RoomType.Treasure:
                Place(Choose(theme.treasures, random), plan, instance.transform);
                break;
            case RoomType.Blessing:
                Place(Choose(theme.blessings, random), plan, instance.transform);
                break;
            case RoomType.Exit:
                Place(theme.exit, plan, instance.transform).GetComponentInChildren<ExitDoor>().Init(this);
                break;
        }
    }

    private RoomSpawnProfileSO ChooseEnemies(RoomPlan plan, ThemeSO theme, System.Random random)
    {
        if (plan.Type == RoomType.Boss)
        {
            return Choose(theme.bosses, random);
        }

        ThemeSO.EnemyGroup[] groups = theme.enemyGroups
            .Where(group => group.firstFloor <= FloorOfTheme + 1 && group.firstDepth <= plan.Depth)
            .ToArray();
        return Choose(groups, random).enemies;
    }

    private static GameObject Place(GameObject prefab, RoomPlan plan, Transform parent)
    {
        return Instantiate(prefab, FloorGrid.CenterOf(plan.Center), Quaternion.identity, parent);
    }

    private static T Choose<T>(IReadOnlyList<T> choices, System.Random random)
    {
        return choices[random.Next(choices.Count)];
    }

    private void ClearFloor()
    {
        for (int i = roomsParent.childCount - 1; i >= 0; i--)
        {
            Remove(roomsParent.GetChild(i).gameObject);
        }

        // Shots and items left behind would lie in the walls of the new floor.
        foreach (EnemyHitbox shot in FindObjectsByType<EnemyHitbox>(FindObjectsSortMode.None))
        {
            Remove(shot.gameObject);
        }

        foreach (Item item in FindObjectsByType<Item>(FindObjectsSortMode.None))
        {
            Remove(item.gameObject);
        }
    }

    // Destroy only works at the end of the frame. Until then the object must not act any more.
    private static void Remove(GameObject target)
    {
        target.SetActive(false);
        Destroy(target);
    }

    private static void PlacePlayer(Vector2 position)
    {
        if (PlayerMovement.Instance == null)
        {
            Debug.LogError("DungeonManager: There is no player in the dungeon.");
            return;
        }

        Rigidbody2D body = PlayerMovement.Instance.GetComponent<Rigidbody2D>();
        body.linearVelocity = Vector2.zero;
        body.position = position;
        body.transform.position = position;
    }
}
