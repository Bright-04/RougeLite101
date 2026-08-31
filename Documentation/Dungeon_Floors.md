# Dungeon Floors

How the floors of a run are made, and how to change them. There are no room prefabs: code plans each floor, and tilemaps show it.

## From plan to fight

| Step | Script | What it does |
|---|---|---|
| Choose | `DungeonManager` | Picks the theme for the floor and starts the steps below |
| Plan | `FloorPlanner`, `RoomShapes` | Places rooms, corridors, doors and obstacles in a `FloorPlan`. The same seed always gives the same floor |
| Look up | `FloorGrid` | Knows for every cell if it is ground, wall, obstacle or outside |
| Draw | `FloorPainter` | Fills the tilemaps with the art of the theme and creates the wall colliders |
| Fight | `DungeonRoom`, `RoomDoor`, `SpawnRules` | Closes the doors, brings in enemies, opens the doors when all are dead |
| Move | `FloorNavigation`, `RouteMap`, `EnemyMover` | Leads enemies around walls and obstacles |

One cell is 1 x 1 unit, which is 16 x 16 pixels. Walls, obstacles and closed doors are on the layer `Wall`. `Walls` answers whether something stands between two points.

## Floors of a run

Every fifth floor is a boss floor: start, arena, exit. The other floors have a main path of fights from the start to the exit, and side branches with one treasure room and one blessing room. The floor after a boss floor starts the next theme.

## Changing things

| Goal | Where |
|---|---|
| Number of fights, enemy groups, bosses, chests, blessings | The theme in `Assets/ScriptableObjects/Themes` |
| Which enemies belong to a group, and how many | The spawn profile in `Assets/ScriptableObjects/SpawnProfiles` |
| When a group appears | `First Floor` and `First Depth` of the group in the theme |
| Look of ground, walls, obstacles and doors | The sheet in `Assets/Sprites/Tilemap/Floors` and the asset in `Assets/ScriptableObjects/FloorArt` |
| Room sizes and shapes | `RoomShapes` |
| The same floor again, to look for a fault | Set `Seed` on the `DungeonManager` in the `Dungeon` scene. The seed of each floor is in the log |

## Rules for enemy prefabs

- Layer `Enemy`, one solid collider at the feet, narrower than the space between two obstacles (3 cells).
- The hit area is a collider next to the `EnemyHealth` component. It may be larger than the body and is then a trigger.
- `EnemyMover` does the walking. The AI only chooses where to go.

The tests `EnemyMovementTests`, `ThemeTests`, `FloorPlannerTests` and `FloorArtTests` check these rules.
