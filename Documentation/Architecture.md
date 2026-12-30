# Architecture

Who owns what, how the main flows work, and the rules that are easy to break. How floors are made is in [Dungeon Floors](./Dungeon_Floors.md).

## Folders

All scripts are in `Assets/Scripts`. A script belongs to the system that owns the behavior, not to the object it sits on.

| Folder | Owns | Main classes |
|---|---|---|
| `Core` | Start-up, input, camera, pause | `GameManager`, `InputManager`, `ActiveInput` (gamepad or keyboard), `GamePause` |
| `Player` | The player's body, stats, money and buffs | `PlayerMovement`, `PlayerStats`, `StatSheet` |
| `Combat` | Damage from the player, shots, spells, hit feedback | `PlayerDamage`, `PlayerProjectile`, `SpellCaster`, `Knockback`, `Flash` |
| `Equipment` | Weapons, armor and what the player wears | `EquipmentManager` (slots), `WeaponHolder` (puts the weapon into the hand), `MeleeWeapon`, `ProjectileWeapon`, `WeaponHoldSO` (how one kind of weapon is held) |
| `Inventory` | Bag, item data, pickups | `InventoryController`, `InventorySO`, `ItemSO`, `Item` |
| `ShopSystem` | Shop, stock and gold display | `ShopInventorySO` (what it can sell), `ShopStock` (what it has now), `ShopWindow` |
| `InteractionSystem` | "Press F" objects and their prompt | `PlayerInteraction`, `InteractionPromptUI` |
| `Construction` | Chests | `Chest` |
| `Enemies` | Health, movement, attacks and bosses | `EnemyHealth`, `EnemyMover`, `EnemyDamage`, `SlimeAI`, `BatAI`, `RangedEnemyAI`, `BossAI` |
| `Dungeon` | Floor plans, drawing, room fights, routes, themes | `DungeonManager`, `FloorPlanner`, `FloorPainter`, `DungeonRoom` |
| `Director` | Adaptive difficulty | `AIDirector`, `RoomRecord`, `DdaScoreCalculator` |
| `Run` | End of a run, stars, the way back to the hub | `RunResultController`, `RunResultSession`, `HubReturn` |
| `Audio` | Sounds and music | `AudioPlayer`, `Sound` (every moment that can be heard), `SoundLibrarySO` (which file belongs to it) |
| `Save` | One save file for everything | `SaveSystem`, `SaveFileStore`, `AutoSaveManager` |
| `UI` | Showing things. No game rules here | `UiWindow` (pauses the game, Escape closes the top one), `PauseMenu`, `BlessingWindow`, `CombatFeedback`, HUD scripts |
| `Editor/Tests` | EditMode tests | |

Authored data is in `Assets/ScriptableObjects` and `Assets/Data`.

## Scenes

`MainMenu`, then `GameHome` (the hub), then `Dungeon`, then `RunResultScene`, then back to the hub. The player and the managers live on between scenes. A scene that brings its own copy destroys it again.

## Combat

```text
Weapon or spell hits -> PlayerDamage works out the damage from the StatSheet. Weapons add a share of the attack damage, staffs and wands a share of the ability power (`WeaponDefinitionSO.PowerShare`). Spells multiply the ability power
-> EnemyHealth takes it, pushes and flashes the enemy, gives rewards on death
-> PlayerDamage.Landed tells CombatFeedback, which shows the number and the health bar

Enemy attack touches the player -> EnemyDamage applies the difficulty
-> Defense takes a share of it (`StatSheet.DamageAfterDefense`). At 0 health PlayerDeath stops the controls, shows the fall and then opens the lose screen
```

- `CombatFeedback` only shows things. `HitImpact` holds the numbers: every hit stops time for a moment and moves the camera, more for a larger share of the health, a critical hit, a kill or a boss. The camera movement can be turned off in the options.
- `CameraFollow` follows the player. In a boss fight it goes up just enough that the boss bar does not cover the boss (`viewHeight` on `BossHealth`).
- `Spring` is the one way to let something swing back: camera kicks, weapon recoil, damage numbers, bodies.
- Every character is drawn by a `BodyPicture` on a child object. Only that object changes its shape, never the character itself, because its colliders would change too.
- `EnemyHitbox` is for shots and hit areas, `EnemyDamageSource` for touching the body.
- Shots, blows and routes ask `Walls` or `FloorNavigation` about walls. They do not cast their own rays.
- `BossAI` chooses a random attack that is ready while the player is near. `SlimeKingAI` and `BnnyAI` only bring the attacks. Every attack shows itself before it hurts, long enough to walk away. Below half health Bnny rests less between attacks.
- The slimes share one animator, `Slime.controller`. Ice and Magma only override its clips.
- Everything that must stop on an enemy's death implements `IEnemyBehaviour`.
- `EnemyDeathAnimation` shows the drawn fall of an enemy (`Fall Frames` on the prefab). Slimes play theirs with the animator.

## Adaptive difficulty

```text
Room starts -> AIDirector.Current counts damage, hits, kills and time in a RoomRecord
Room cleared -> DdaScoreCalculator gives 0 to 100
-> AIDirector chooses Assist, Balanced or Challenge
-> DdaRuntimeModifiers change number, health, damage and speed of the next enemies
```

The difficulty changes health and damage of bosses less than those of other enemies.

Enemies also grow from floor to floor. `EnemyGrowthSO` holds the numbers, `DungeonManager` gives those of the current floor to `AIDirector`, and they are multiplied with the difficulty.

## End of a run

A run is won at the exit of the last floor and lost when the player dies. `RunResultSession` carries the result into `RunResultScene`. Stars follow the health that is left: 1 star always, 2 from 40 %, 3 from 70 %. A loss gives none. The end of a run also clears the saved shops, so the hub has new goods.

## Sound

- `AudioPlayer` creates itself from `Assets/Resources/AudioPlayer` before the first scene and lives until the game closes. Everything calls `AudioPlayer.Play(Sound.X)`; without a player, as in tests, nothing happens.
- `Assets/Data/SoundLibrary` holds the file and the volume for every sound. To change a sound, change it there.
- `SceneMusic` sets the music of a scene, the theme that of a floor, and `DungeonRoom` that of a boss fight.
- The files come from `Documentation/Tools/make_sounds.py`, which calculates them. They have no foreign licence.
- Every `Button` needs a `ButtonSound`. `AudioTests` finds the ones without.

## Gamepad

- `ActiveInput` knows which device the player used last. `KeyHint` texts and the prompts follow it.
- `GamepadFocus` keeps one button in focus while a menu is open and draws the frame around it. A scene that is a menu itself calls `GamepadFocus.UseScreen`.
- `StickAim` picks the place for spells, because a stick gives only a direction.
- Every action in `Player Controls.inputactions` needs a gamepad button. `GamepadTests` finds the ones without.

## Saves

- `SaveSystem` holds one `GameSaveData` in memory. `SaveFileStore` writes it to `GameSaves/save-v2.json` through a temporary file and keeps `save-v2.backup.json`.
- A damaged file is renamed to `.damaged-<time>`, never deleted. A file that cannot be opened, because another program holds it, is not touched, and nothing is saved until the next start.
- `AutoSaveManager` loads the player at the start and saves every minute, when the game closes and through `AutoSaveManager.SaveNow()`.
- Saves store the text `ItemId` of an item, and `ItemDatabase` finds the item by it. Never save `GetInstanceID`, which changes with every start.
- An item that replaces another one lists the old id in `formerIds`, so old saves still find it.
- `ItemDatabase` is the only list of items and holds weapons and armor too. `ItemDataTests` finds items that are missing there and ids that are empty or used twice.

## Rules

- Move assets in Unity, so their `.meta` files move with them.
- Rename a serialized field only with `[FormerlySerializedAs]`.
- `Player Controls.cs` is generated from `Player Controls.inputactions`. Change the second one.
- `com.unity.pipeline` in `Packages/manifest.json` is a local tool and stays out of commits.
