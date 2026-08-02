# Phase 1: Stable

Status: approved 2026-12-27.

## Why

RougeLite101 is an incomplete prototype. The later phases (combat feel, visuals, content) need a base where a run can start, end and start again correctly, progress is kept, and the numbers mean what they say.

## Goals

- A player can play run after run without restarting the game.
- Nothing the player owns disappears.
- Stats, damage and adaptive difficulty do what the UI says they do.

## Not in this phase

- New rooms, enemies, bosses, weapons, art or sound.
- Balance. This phase removes test values and corrects formulas. Tuning comes with combat feel.
- Volume and resolution settings.
- The AI Director's "intensity" value. Nothing in gameplay reads it, so it stays as it is until something needs it.

## What would make this a failure

- Prefab or scene references break.
- The fixes turn into a rewrite of systems that already work.

## Approaches

| Approach | Trade-off |
|---|---|
| **Fix in place, replace only the save format (chosen)** | Smallest change. Keeps scene and prefab wiring. The existing structure stays imperfect. |
| Rewrite the run, save and stats systems | Cleaner result, but weeks of risk for problems that are mostly a few lines each. |
| Patch only the crash-level bugs | Fastest, but broken stats and lost items would undermine the combat phase. |

For saves, converting old files was considered and rejected. The new format starts fresh, and the old files are left untouched on disk.

## Batch 1: Run loop

| Problem | Change |
|---|---|
| The player can't be hurt after one death | Returning to the hub fully restores the player: alive, full HP and mana, temporary buffs cleared. The same method runs for win, loss and quitting to the hub. |
| Pause doesn't stop the game | One small owner of game time. The pause menu and the inventory both stop time. Leaving a scene always resumes it. |
| The loss screen reports full HP | Show the floor reached. The win screen keeps stars and remaining HP. |
| The loss screen is misaligned | Fix the panel and button layout. |
| The gold display is wrong after loading | Loading gold notifies the HUD, as spending and earning already do. |
| The bottom HUD row is cut off | Fix anchoring. Check at 1280x720, 1920x1080 and 1920x1200. |
| The boss bar drops while the boss is invulnerable | The bar shows the boss's real health instead of keeping its own count. |

## Batch 2: Saves and items

**Save format.** One versioned JSON file, `GameSaves/save-v2.json`, holds stats, gold, both bags, equipment, hub position and shops.

- Each save writes a temporary file first, then swaps it in and keeps the previous save as a backup.
- If the file can't be read, the game loads the backup. If that fails too, it starts a new game. The unreadable file is renamed and kept, never deleted.

**New game.** The bag assets currently contain leftover test items, which a fresh save would inherit. A new game starts with both bags empty, the two starting weapons already set on the player, 500 gold, and full shop stock.

**Items.**

| Problem | Change |
|---|---|
| 14 of 16 armor pieces are missing from the item database | Add them. An automated check fails if any item is missing or shares an ID. |
| Buying with a full bag loses gold and the item | Check for space before charging. If the items don't fit, nothing is charged and the shop says why. |
| The Sell list can point at the wrong slot | Refreshes use the same list the screen was built from. |
| Restock repeats once per missed minute | Restock once, then set the next time from now. |
| Shop stock loads by position | Load by item ID. |

## Batch 3: Numbers

**Remove test values**

- Regular enemies use the health on their prefabs (20 to 34) instead of at least 150.
- Enemy hits use their own damage (5 to 30) instead of at least 25.
- The adaptive difficulty score currently reaches its worst damage rating after losing 12.5% of max HP, and its worst hit rating after two hits in a normal room. Those multipliers (8x and 4x) are removed.

Enemies will die much faster after this. That is expected until the combat phase tunes them.

**Fix formulas**

| Stat | Rule |
|---|---|
| Crit chance | Between 0% and 100%. A total of zero or less means 0%, not 100%. |
| Crit damage | Never below 1x. |
| War blessing | +20% crit chance and +0.5x crit damage, instead of +2000% and +50x. |
| Melee and ranged weapons | Weapon damage + attack damage, then crit. Ranged weapons ignore both today. |
| Spells | Spell damage + ability power. No crit. |
| Move speed | Movement reads the current stat. No item grants move speed yet, so this only prepares for one. |
| Stamina | Removed from stats, levelling, saves and the stats screen. |

**HP regen stays off.** The code says it was turned off on request so that waiting can't distort adaptive difficulty. It is a deliberate choice, not a leftover test value. The HP regen gained per level, which has no effect, is removed.

**Adaptive difficulty**

- The first room's result is no longer wiped when the Director starts.
- History resets when a new run starts, not on death, so it can still be exported after a loss.
- Slime King and Bnny health and damage adapt too, over a narrower range than regular enemies: health from 0.8x to 1.25x.

## Batch 4: Map generation

Added on 2026-12-27 at the owner's request. Design: `2026-12-27-map-generation-design.md`. Work starts after its approval.

The owner is not satisfied with the prototype's generated maps. This includes the walls and borders. The Forest room test on `spike/forest-room-visual-test` is not what is meant here.

To cover in the design:

- How rooms are placed and connected (`DungeonManager`, `RoomTemplate`), and how much floors differ from each other.
- Walls, doors and room borders: how they look, whether they line up, and whether their colliders match.
- What stays in this phase (layout, borders, colliders) and what belongs to the visual upgrade (final art).

## Constraints

- Preserve GUIDs and serialized references. Any serialized field that is removed or renamed is listed in the batch report.
- `team-final` and `main` stay untouched. Work happens on `fix/phase-1-stable`.
- `com.unity.pipeline`, which lets the Unity CLI drive the editor for testing, stays as an uncommitted local change.
- Saves are backed up before any test run and restored afterwards.

## How each batch is checked

- Unity compiles with no errors, and there are no missing scripts or broken references.
- Automated tests cover the rules that don't need a scene: damage and crit, shop purchases, restock, item database, and save, load and damaged-file recovery. The game code has no assembly definitions, so the tests go in an Editor folder to avoid reorganising it.
- Play checks in the editor:
  1. Menu, hub, dungeon, die, return, then take damage in a second run.
  2. Win from floor 15, return, start another run.
  3. Pause during a fight and confirm enemies stop.
  4. Equip armor, save, restart, confirm it is still there.
  5. Buy with a full bag.
  6. Fight the boss under each difficulty profile.
- After batch 3, a standalone Windows build plays through check 1.

## Left to the builder

File layout, names, how game time ownership is implemented, and the order of work inside each batch.
