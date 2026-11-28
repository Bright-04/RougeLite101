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

Every fifth floor is a boss floor: start, arena, exit. The other floors have a main path of fights from the start to the exit, and side branches with one treasure room and one blessing room. The floor after a boss floor starts the next theme. The Slime King waits on floor 5 in the Forest, Bnny on floors 10 and 15 in Dark Fantasy.

## Changing things

| Goal | Where |
|---|---|
| Number of fights, enemy groups, bosses, chests, blessings | The theme in `Assets/ScriptableObjects/Themes` |
| Which enemies belong to a group, and how many | The spawn profile in `Assets/ScriptableObjects/SpawnProfiles` |
| How strong enemies are on each floor | `Assets/ScriptableObjects/EnemyGrowth`. The values on the prefabs count for floor 1, those of the bosses for floor 5 |
| When a group appears | `First Floor` and `First Depth` of the group in the theme |
| What chests hold | `ChestLoot` in `Assets/ScriptableObjects/InventoryItems`, which also sets how often it is a weapon. The chances for each rarity are in `Chest` |
| Look of ground, walls, obstacles and doors | The sheet in `Assets/Sprites/Tilemap/Floors` and the asset in `Assets/ScriptableObjects/FloorArt` |
| Shadow of an obstacle | `ObstacleShadows` in the same folder, and `Shadow` of the obstacle in the same asset. Every obstacle needs one |
| How dark ground and walls are, light around the player | `Ground Tint` and `Player Lamp` in the same asset |
| Rock around the rooms, second row of the back walls | `Rock` and `Upper Wall` in the same asset. Both are optional. `RockFade` decides how far the rock can be seen |
| Torches on the back walls | `Torch` and `Torch Lamp` in the same asset. `TorchSpots` chooses the places |
| Fireflies, embers | `Air` in the same asset. What all themes share is in `Floating Specks` below the camera of the `Dungeon` scene |
| Room sizes and shapes | `RoomShapes` |
| The same floor again, to look for a fault | Set `Seed` on the `DungeonManager` in the `Dungeon` scene. The seed of each floor is in the log |

## Light

Only ground and walls are darkened, by tinting their tilemaps. Characters, obstacles and items keep their full colours. Things that glow have a `Light2D` on a child called `Glow`: fire, magic shots, the portal and the statues.

Every scene in which something can glow needs a white global light. Without one, the first light turns everything out of its reach black. `LightTests` checks this.

## Rules for enemy prefabs

- Layer `Enemy`, one solid collider at the feet, narrower than the space between two obstacles (3 cells).
- The hit area is a collider next to the `EnemyHealth` component. It may be larger than the body and is then a trigger.
- `EnemyMover` does the walking. The AI only chooses where to go.

The tests `EnemyMovementTests`, `ThemeTests`, `FloorPlannerTests` and `FloorArtTests` check these rules.
