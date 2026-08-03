# Map Generation Implementation Plan (Phase 1, Batch 4)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace the room prefabs and corridor pieces with floors that are planned in code, drawn as one tilemap, and understood by the enemies.

**Architecture:** Plain C# classes decide the floor and know every cell. MonoBehaviours only draw it, run the fights and move the enemies. `DungeonManager` calls the parts in order.

**Tech Stack:** Unity 6000.3.13f1, URP 2D, Tilemap, NUnit EditMode tests in `Assets/Scripts/Editor/Tests/`.

**Spec:** `docs/superpowers/specs/2026-12-27-map-generation-design.md`

## Global Constraints

- One cell is 1x1 unit. Corridors and doors are 5 cells wide. Corridors are 4 to 8 cells long.
- Fights per normal floor: 3, 4, 4, 5. At least 3 are on the main path.
- Room sizes: rectangle 15x13 to 23x17, L-shape 21x19, cross 23x21, round 21x21, pillar hall 23x19, wide arena 29x21, boss arena 31x23.
- Obstacles: never within 3 cells of a door, 3 free cells around each, never cutting a room in two.
- Enemies appear at least 6 units from the player.
- 50 attempts, then a straight line of rooms.
- All walls are on the layer `Wall`. No tile is rotated.
- `DungeonManager` and `ThemeSO` keep their GUIDs. Old prefabs are deleted only after a search shows no use.
- Commits are small, conventional and carry no attribution lines. No push.

## Review Focus

1. The player walks back into the corridor while the doors close: they must not be locked in or out. (Task 5)
2. An enemy is knocked back into a wall or a corner: it must walk on afterwards. (Task 6)
3. A room whose enemies all die before the last one has appeared must not open early. (Task 5)
4. The next floor is created while enemies or shots of the old floor still exist: they must be gone. (Task 5)
5. The player stands behind an obstacle: enemies that shoot must not wait forever. (Task 6)

---

### Task 1: Plan a floor

**Files:** Create `Assets/Scripts/Dungeon/Generation/{FloorPlan,FloorPlanner,RoomShapes}.cs`, test `FloorPlannerTests.cs`, `RoomShapesTests.cs`.

**Produces:**
- `enum RoomShape { Rectangle, LShape, Cross, Round, PillarHall, WideArena, BossArena }`
- `class RoomPlan { RoomType Type; RoomShape Shape; RectInt Area; int Depth; bool IsOnMainPath; HashSet<Vector2Int> Floor; List<ObstaclePlan> Obstacles; List<DoorPlan> Doors; Vector2Int Center; bool IsFight; }`
- `class DoorPlan { Vector2Int Side; RectInt Area; }`, `class CorridorPlan { RoomPlan From, To; RectInt Area; }`, `struct ObstaclePlan { int Kind; RectInt Area; }`
- `class FloorPlan { int Seed; List<RoomPlan> Rooms; List<CorridorPlan> Corridors; RoomPlan Start; }`
- `class FloorSettings { int Fights; bool IsBossFloor; Vector2Int[] ObstacleSizes; Vector2Int PillarSize; }`
- `static FloorPlan FloorPlanner.Plan(FloorSettings settings, int seed)`, `static FloorPlan FloorPlanner.PlanStraightLine(FloorSettings settings, int seed)`

- [ ] Write tests over 500 seeds for 3, 4 and 5 fights and for a boss floor: `RoomsDoNotTouch` (3 free cells between rooms that are not joined), `EveryRoomIsReachable`, `HasOneStartExitShopAndBlessing`, `HasTheRightNumberOfFights`, `AtLeastThreeFightsBeforeTheExit`, `ShopAndBlessingAreOnSideBranches`, `FightsInARowDifferInShape`, `SameSeedGivesTheSameFloor`, `DifferentSeedsGiveDifferentFloors`, `StraightLineAlwaysWorks`.
- [ ] Write shape tests for each shape over 50 seeds: `GroundIsConnected`, `DoorsLeadToGround`, `ObstaclesKeepTheirDistance`, `EveryDoorCanBeReached` with a body 2 cells wide.
- [ ] Run: they fail because the types do not exist. Implement. Run: they pass. Commit.

### Task 2: Know every cell

**Files:** Create `FloorGrid.cs`, `WallPart.cs`, test `FloorGridTests.cs`.

**Produces:**
- `enum CellKind { Outside, Ground, Wall, Obstacle }`
- `class FloorGrid { FloorGrid(FloorPlan plan); RectInt Bounds; CellKind this[Vector2Int cell]; bool IsWalkable(Vector2Int); static Vector2Int CellAt(Vector2 world); static Vector2 CenterOf(Vector2Int cell); bool HasRoomFor(Vector2 point, float radius); bool HasClearLine(Vector2 from, Vector2 to, float radius); }`
- `enum WallPart { Top, Bottom, Left, Right, CornerTopLeft, CornerTopRight, CornerBottomLeft, CornerBottomRight, BlockTopLeft, BlockTopRight, BlockBottomLeft, BlockBottomRight }`
- `static WallPart WallParts.At(FloorGrid grid, Vector2Int cell)`

- [ ] Tests: `EveryGroundCellIsClosedIn` (no ground next to outside, 500 seeds), `NoWallHasGroundOnOppositeSides`, one test case per `WallPart`, `ClearLineStopsAtWallsAndObstacles`.
- [ ] Fail, implement, pass, commit.

### Task 3: Tiles for both themes

**Files:** Create `Data/FloorTilesSO.cs`, `Assets/Sprites/Tilemap/Forest/ForestWalls.png` (made from `TilesetWallSimple.png`, with the missing block corners), `Assets/ScriptableObjects/FloorTiles/{Forest,DarkFantasy}.asset` and their tiles. Test `FloorTilesTests.cs`.

**Produces:** `FloorTilesSO { TileBase[] ground; TileBase[] Wall(WallPart part); TileBase outsideFill; TileBase[] outsideDecoration; int decorationSpacing; Color background; }`

- [ ] Test `ThemeHasATileForEveryWallPart` for both assets. Fail, create, pass, commit.

### Task 4: Draw the floor

**Files:** Create `Runtime/FloorPainter.cs`; add the layer `Wall`.

**Produces:** `void FloorPainter.Paint(FloorGrid grid, FloorTilesSO tiles, int seed)`, `void Clear()`. Tilemaps: outside, ground, walls (with composite collider on `Wall`), front walls (drawn over characters).

- [ ] Test `EveryWallCellHasATileAndACollider`. Fail, implement, pass, commit.
- [ ] Look at one picture per theme. Fix what does not join.

### Task 5: Rooms, enemies and doors

**Files:** Create `Runtime/{DungeonRoom,RoomDoor,RoomSpawner}.cs`, `Generation/SpawnRules.cs`, `Prefabs/Rooms/Portal.prefab`; modify `DungeonManager`, `ThemeSO`, `DdaTelemetryService`; tests `SpawnRulesTests.cs`.

**Produces:**
- `static List<GameObject> SpawnRules.ChooseEnemies(RoomSpawnProfileSO profile, Func<int,int> scaleTotal, System.Random random)`
- `static bool SpawnRules.TryFindPlace(FloorGrid grid, RoomPlan room, Vector2 player, float bodyRadius, System.Random random, out Vector2 place)`
- `DungeonRoom { RoomPlan Plan; bool IsBossRoom; bool IsLocked; void Init(RoomPlan, RoomSpawnProfileSO, IReadOnlyList<RoomDoor>, FloorGrid) }`
- `RoomDoor { void Close(); void Open(); bool IsClosed }`
- `DungeonManager` keeps `currentFloor`, `maxFloor`, `bossEveryXFloor`, `seed`, `themes`, `currentThemeIndex`, `IsCurrentFloorBossFloor`, `LoadNextFloor()`, `GenerateFloor()`.

- [ ] Tests: `EnemiesAppearAwayFromThePlayer`, `EnemiesAppearOnFreeGround`, `EnemyCountFollowsTheDifficulty`. Fail, implement, pass, commit.
- [ ] Switch `DungeonManager`. In play: lock, clear, open, next floor, boss floor, Review Focus 1, 3 and 4. Commit.

### Task 6: Enemies find their way

**Files:** Create `Generation/RouteMap.cs`, `Runtime/FloorNavigation.cs`, `Enemies/Common/EnemyMover.cs`; modify slime, bat and ranged enemies, `EnemyProjectile` prefabs and enemy prefabs; delete `SlimePathFinding`, `BatPathFinding`, `DungeonNavigationProvider`. Tests `RouteMapTests.cs`.

**Produces:**
- `class RouteMap { RouteMap(FloorGrid grid); void SetGoal(Vector2Int cell); bool TryGetNextPoint(Vector2 from, float radius, out Vector2 next); }`
- `class FloorNavigation : MonoBehaviour { static FloorNavigation Current; FloorGrid Grid; Vector2 Steer(Vector2 from, Vector2 target, float radius); bool HasLineOfSight(Vector2, Vector2); bool TryGetPlaceNear(Vector2 origin, float radius, out Vector2 place); }`
- `class EnemyMover : MonoBehaviour { void MoveTo(Vector2 target, float speed); void Stop(); bool HasTarget; Vector2 Target; float CurrentSpeed; }`

- [ ] Tests: `RouteReachesThePlayerFromEveryCell` (all shapes, 50 seeds, body 2 cells wide), `RouteNeverCrossesAWall`. Fail, implement, pass, commit.
- [ ] Solid bodies get the size of the feet. A separate trigger area keeps today's hit size. All enemies are on `Enemy`.
- [ ] Straight shots stop at `Wall`. Arrow rain, fire storm and thrown slime do not.
- [ ] In play: each enemy type walks around an L-shape. Review Focus 2 and 5. Commit.

### Task 7: Contents and enemy lists

- [ ] `ThemeSO` lists contents for shop and blessing rooms, and enemy lists with the earliest floor and depth for each. Dark Fantasy gets chests and blessings. `Yesy.asset` is deleted. Test: `EveryThemeCanFillEveryRoom`. Commit.

### Task 8: Remove the old parts and check everything

- [ ] Search for uses, then delete the old scripts, prefabs and room editor tools named in the spec. Commit.
- [ ] All tests, pictures of 10 floors per theme, a boss floor, a floor change, a Windows build run.
- [ ] Update the architecture document. Restore the owner's saves and compare them with the backup.
