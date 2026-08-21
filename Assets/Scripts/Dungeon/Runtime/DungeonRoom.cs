using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Runs the fight of one room: closes the doors once the player is inside, brings in the enemies,
/// and opens the doors when all of them are dead.
/// </summary>
public class DungeonRoom : MonoBehaviour
{
    private const float DistanceFromDoor = 0.5f;

    private readonly List<EnemyHealth> enemies = new List<EnemyHealth>();
    private readonly List<EnemyMover> movers = new List<EnemyMover>();

    private RoomPlan plan;
    private FloorGrid grid;
    private RoomSpawnProfileSO profile;
    private IReadOnlyList<RoomDoor> doors;
    private System.Random random;
    private bool hasStarted;

    public RoomPlan Plan => plan;
    public bool IsBossRoom => plan.Type == RoomType.Boss;
    public bool IsLocked { get; private set; }

    public void Init(RoomPlan roomPlan, FloorGrid floorGrid, RoomSpawnProfileSO spawnProfile, IReadOnlyList<RoomDoor> roomDoors, System.Random roomRandom)
    {
        plan = roomPlan;
        grid = floorGrid;
        profile = spawnProfile;
        doors = roomDoors;
        random = roomRandom;
    }

    private void Update()
    {
        if (IsLocked)
        {
            KeepFightersInside();
        }

        if (!hasStarted && profile != null && PlayerMovement.Instance != null && IsWellInside(PlayerMovement.Instance.Body.bounds))
        {
            hasStarted = true;
            StartCoroutine(Fight());
        }
    }

    // The doors stand outside the room's area, so a body inside is clear of them.
    private bool IsWellInside(Bounds body)
    {
        return body.min.x >= plan.Area.xMin + DistanceFromDoor && body.max.x <= plan.Area.xMax - DistanceFromDoor &&
               body.min.y >= plan.Area.yMin + DistanceFromDoor && body.max.y <= plan.Area.yMax - DistanceFromDoor;
    }

    // A strong push can press a body through a door. Without this, the fight could never end.
    private void KeepFightersInside()
    {
        Collider2D player = PlayerMovement.Instance != null ? PlayerMovement.Instance.Body : null;
        if (player != null && IsOutside(player.bounds.center))
        {
            Vector2 offset = player.attachedRigidbody.position - (Vector2)player.bounds.center;
            Vector2 place = NearestPlaceInside(player.bounds.center, Mathf.Max(player.bounds.extents.x, player.bounds.extents.y));
            player.attachedRigidbody.position = place + offset;
            player.transform.position = place + offset;
        }

        foreach (EnemyMover mover in movers)
        {
            if (mover != null && mover.enabled && IsOutside(mover.Center))
            {
                mover.PlaceAt(NearestPlaceInside(mover.Center, mover.BodyRadius));
            }
        }
    }

    private bool IsOutside(Vector2 point)
    {
        return !plan.Floor.Contains(FloorGrid.CellAt(point));
    }

    private Vector2 NearestPlaceInside(Vector2 point, float radius)
    {
        return plan.Floor
            .Select(FloorGrid.CenterOf)
            .Where(place => grid.HasRoomFor(place, radius))
            .OrderBy(place => (place - point).sqrMagnitude)
            .DefaultIfEmpty(FloorGrid.CenterOf(plan.Center))
            .First();
    }

    private IEnumerator Fight()
    {
        DdaTelemetryService telemetry = DdaTelemetryService.Instance;
        List<GameObject> prefabs = SpawnRules.ChooseEnemies(
            profile,
            total => telemetry != null ? telemetry.ScaleSpawnTotal(total, IsBossRoom) : total,
            random);
        if (prefabs.Count == 0)
        {
            yield break;
        }

        if (telemetry != null)
        {
            telemetry.BeginRoom(this, IsBossRoom);
        }

        SetLocked(true);
        yield return new WaitForSeconds(profile.initialDelay);

        foreach (GameObject prefab in prefabs)
        {
            Spawn(prefab);
            if (profile.spawnGradually)
            {
                yield return new WaitForSeconds(Random.Range(profile.perSpawnDelayRange.x, profile.perSpawnDelayRange.y));
            }
        }

        yield return new WaitUntil(() => enemies.TrueForAll(enemy => enemy == null || enemy.IsDead));

        SetLocked(false);
        if (telemetry != null)
        {
            telemetry.EndRoom(this);
        }
    }

    private void Spawn(GameObject prefab)
    {
        (Vector2 bodyCenter, float bodyRadius) = SpawnRules.BodyOf(prefab);
        Vector2 place = FloorGrid.CenterOf(plan.Center);
        if (!IsBossRoom && !SpawnRules.TryFindPlace(grid, plan, PlayerMovement.Instance.Body.bounds.center, bodyRadius, random, out place))
        {
            Debug.LogWarning($"DungeonRoom: {prefab.name} does not fit into {name}. It appears in the middle.", this);
        }

        GameObject instance = Instantiate(prefab, place - bodyCenter, Quaternion.identity, transform);
        if (DdaTelemetryService.Instance != null)
        {
            DdaTelemetryService.Instance.ApplyCurrentProfileToEnemy(instance);
        }

        enemies.Add(instance.GetComponentInChildren<EnemyHealth>());
        if (instance.TryGetComponent(out EnemyMover mover))
        {
            movers.Add(mover);
        }

        if (IsBossRoom && BossEncounterController.Instance != null)
        {
            BossEncounterController.Instance.RegisterBoss(instance.GetComponentInChildren<EnemyDeathNotifier>());
        }
    }

    private void SetLocked(bool isLocked)
    {
        IsLocked = isLocked;
        foreach (RoomDoor door in doors)
        {
            if (isLocked)
            {
                door.Close();
            }
            else
            {
                door.Open();
            }
        }
    }
}
