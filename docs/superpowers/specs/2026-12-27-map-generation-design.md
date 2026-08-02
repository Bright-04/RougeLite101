# Map Generation Design (Phase 1, Batch 4)

Date: 2026-12-27
Status: waiting for approval
Parent: `2026-12-27-phase-1-stable-design.md`, "Batch 4: Map generation"

## Why

The owner is not satisfied with the generated maps, including the walls and borders. The game needs floors that differ from each other, rooms that are interesting to fight in, and walls that look and behave like walls.

## What is wrong today

| Area | Finding |
|---|---|
| Layout | Every normal floor starts in cell (3, 2) of a 4x4 grid and has 4 rooms besides start and exit. Two of them are the shop and blessing rooms, so a floor has only 2 fights. |
| Rooms | All rooms are squares: 15x15 or 23x23. Each theme has one enemy room, and it is empty. |
| Walls | One wall strip is turned by 0, 90, 180 or 270 degrees for the four sides, so shading and height are wrong on three of them. Corners are separate pillars. |
| Corridors | Built from pieces 1 unit long, moved by hand-tuned offsets. |
| Doors | A locked door is an invisible 3x3 box. The player cannot see that a room is locked. |
| Outside | Plain dark background. |
| Layers | The walls of small rooms are on the `Player` layer and those of large rooms on `Default`. |
| Enemies and walls | Slimes and bats look for walls on the layers `Obstacle` and `Environment`. Neither exists, so they never steer around walls. |
| Enemy layers | `SkeletonMage`, `TribalArcher` and `TribalMage` are on `Default` instead of `Enemy`. |
| Enemy shots | Most enemy shots have no wall layer set, so walls do not stop them. |
| Enemy placement | Enemies appear anywhere in the room's square, also right on the player. |
| Dark Fantasy | The blessing room can only contain a tree or a bush. The shop room is empty. The boss room uses the Forest boss. |
| Spawn lists | 12 lists of enemies exist. Only 3 are used. |

## Goals

- Two floors in a row never feel like the same map.
- Walls, corners, doors and corridors join without gaps, and their colliders match what is drawn.
- The player always sees whether a door is open or closed.
- Every floor can be finished. No enemy or player can get stuck or appear inside a wall.
- Enemies find their way around walls and obstacles.
- The generator is small, tested pieces instead of one large class.

## Non-goals

- Final art, lighting, particles and animated decoration (phase 3).
- New enemies, bosses or a third theme (phase 4). Floors 11 to 15 keep using Dark Fantasy until then.
- A minimap, secret rooms or destructible walls.
- Balancing enemy numbers beyond the number of fights per floor (phase 2).

## Approaches

1. **Separate rooms joined by short corridors, drawn as one tilemap (chosen).** Keeps the room rules the game already has: lock, spawn, clear, score. Gives ranged enemies and the Slime King space.
2. Rooms directly next to each other. Works best with small rooms of one size and a fixed camera. This game has large rooms and a camera that follows the player.
3. One open area such as a cave. It has no clear room to lock or to score, so spawning and adaptive difficulty would need a new design.

The owner chose the first on 2026-12-27.

For room shapes, code creates them from a few rules. Hand-made room prefabs were the alternative: they give more control for each room, but need many prefabs per theme and bring back the join problems. Boss, shop and blessing rooms still use hand-made contents placed at the room's centre.

## The floor

```text
              [shop]
                 |
[start]--[fight]--[fight]--[fight]--[exit]
                              |
                          [blessing]--[fight]
```

- A main path leads from the start to the exit. One to three side branches leave it.
- Every normal floor has one start, one exit, one shop and one blessing room. The shop and blessing rooms are always on side branches.
- Number of fights, by the floor's place in its group of five: 3, 4, 4, 5. At least 3 of them are on the main path, so the exit cannot be reached without fighting.
- The start can be anywhere, and the path can turn in any direction.
- Corridors are straight, 5 units wide and 4 to 8 units long.
- Boss floors stay simple: start, boss room, exit.
- The same seed always gives the same floor. The seed is written to the log, so a bad floor can be repeated.
- If the rooms do not fit after 50 attempts, the generator places them in a straight line. A floor is therefore always created.

## The rooms

| Shape | Size (units) | Used for |
|---|---|---|
| Rectangle | 15x13 to 23x17 | Start, exit, shop, blessing, fights |
| L-shape | 21x19 | Fights |
| Cross | 23x21 | Fights |
| Round | 21x21 | Fights, blessing |
| Pillar hall | 23x19 | Fights |
| Wide arena | 29x21 | Late fights |
| Boss arena | 31x23 | Boss |

Two fights in a row never use the same shape.

Obstacles (rocks, trees, rubble, pillars) are placed by three rules: never within 3 units of a door, always 3 units of free space around them, and never where they cut the room into two parts.

## Walls, doors and the outside

The whole floor is drawn on shared tilemaps: ground, walls, front walls and outside. Each wall tile is chosen from its neighbours. No tile is rotated.

- Walls at the top of a room show their front. Walls at the bottom are drawn in front of characters, so a character can stand behind them.
- Wall colliders come from the same tiles that are drawn. All of them are on one new layer, `Wall`.
- Doors are visible objects at the end of a corridor. They close when the player is fully inside the room and open when the last enemy dies.
- The outside is filled: dense trees in Forest, dark rock in Dark Fantasy.

Mock-ups made from art that is already in the project. They show walls and borders only, not final decoration:

![Dark Fantasy](images/map-mockup-dark.png)
![Forest](images/map-mockup-forest.png)

The Dark Fantasy wall set has every corner that is needed. The Forest set lacks the inward corners, which is visible on the round room. Those tiles are made from the existing pixels in this batch.

## Fights

- Enemies appear on free ground, at least 6 units from the player, where their body fits.
- The enemy list of a room depends on how far the floor and the room are. All useful lists get used, and Dark Fantasy gets its own. `Yesy`, a leftover test list, is removed.
- The Dark Fantasy shop and blessing rooms get the same contents as in Forest.
- The Dark Fantasy boss stays the Slime King for now. Bnny needs its missing big slash first (phase 4).
- Adaptive difficulty keeps working on rooms as it does now.

## Enemies and walls

- Enemies walk straight when nothing is in the way. Otherwise they follow a route over the floor's cells. All enemies in a room share one route map, updated when the player enters another cell.
- `SlimePathFinding` and `BatPathFinding`, which are nearly the same, become one movement component.
- The skeletons' solid bodies are more than 4 units wide, nearly as wide as a corridor. Solid bodies shrink to the size of the feet. The area where the player can hit them stays as large as it is now.
- Arrows and straight shots stop at walls. Attacks from above, such as arrow rain and thrown slime, do not.

## Code structure

| Part | Responsibility | Kind |
|---|---|---|
| `FloorPlanner` | Decides rooms, branches, positions and corridors from a seed | Plain C# |
| `RoomShapes` | Creates the ground cells of each shape and places obstacles | Plain C# |
| `FloorGrid` | Knows what each cell is: ground, wall, door, obstacle, outside | Plain C# |
| `RouteMap` | Finds the way to the player over the grid | Plain C# |
| `FloorPainter` | Draws the grid with the theme's tiles | MonoBehaviour |
| `DungeonRoom` | Lock, clear and score one room | MonoBehaviour |
| `RoomSpawner` | Chooses and places enemies | MonoBehaviour |
| `RoomDoor` | Shows, closes and opens one door | MonoBehaviour |
| `DungeonManager` | Starts the parts in order and changes floors | MonoBehaviour, keeps its GUID |
| `ThemeSO` | Tiles, obstacles, room contents and enemy lists of a theme | ScriptableObject, keeps its GUID |

Removed when nothing uses them any more: `RoomTemplate`, `RoomNode`, `ConnectionPoints`, `StructureRandomizer`, `DungeonNavigationProvider`, `SpawnPackSO`, the room, wall, door and corridor prefabs, and the room editor tools.

## Checks

- Automatic tests over 500 seeds for each kind of floor: no rooms overlap, every room can be reached, exactly one start, exit, shop and blessing room, the right number of fights, and the same seed gives the same floor.
- Automatic tests for each shape: the ground is one connected area, doors are free, and the largest enemy can reach every door.
- An automatic test that every wall cell gets a tile and a collider, for both themes.
- In play: pictures of 10 floors per theme, each enemy type walking around an L-shape, doors closing and opening, a boss floor, and a floor change.
- A Windows build run at the end, as in batch 3.

## Risks

- The `Wall` layer changes `ProjectSettings/TagManager.asset` and the collision settings.
- Many prefabs are removed. Each one is checked for remaining uses first.
- Longer floors make a run longer. The number of fights is one setting per theme, so it is easy to change.
- The source and licence of the tilesets are not recorded in the project. This must be settled before a public release.

## Order of work

Each step leaves the game playable and has its own commits.

1. `FloorPlanner`, `RoomShapes` and `FloorGrid` with tests. Nothing changes in the game yet.
2. Tiles for both themes and `FloorPainter`, including the missing Forest corners.
3. `DungeonRoom`, `RoomSpawner` and `RoomDoor`. `DungeonManager` switches to the new floors.
4. `RouteMap`, enemy movement, enemy bodies and layers, and shots that stop at walls.
5. Contents for Dark Fantasy rooms and the enemy lists.
6. Removal of the old parts, all checks, and the documentation.
