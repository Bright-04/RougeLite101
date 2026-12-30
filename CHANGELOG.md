# Changelog

Versions follow [Semantic Versioning](https://semver.org). Before 1.0.0 the middle number goes up for new content and the last one for fixes.

## 0.32.0

Most of the game has been rebuilt. Saves from 0.31.0 and older are not read, so you start a new game.

### New

- Floors are generated from a plan: a main path, side rooms with chests or blessings, and rooms that lock until the fight is over.
- Two boss fights: the Slime King on floor 5, Bnny on floors 10 and 15.
- Enemies and bosses grow stronger from floor to floor.
- 70 weapons and 16 pieces of armor with rarity, price and bonuses, found in chests and in the shop.
- Three spells: Fireball, Lightning and Frost Nova. Spells and staffs grow with ability power.
- The shop sells potions and new equipment after every run.
- Sound effects and music, with a volume slider for each.
- The whole game can be played with a gamepad. Hints on the screen show the buttons of the device in use.
- Hit-stop, camera shake, recoil, damage numbers and enemy health bars.
- Drawn deaths, shadows and hit flashes for the enemies, torches and light in the dungeon.
- New windows for bag, shop, stats, pause, options and results.

### Changed

- All progress is kept in one save file with a backup.
- Defense takes a share of each hit instead of blocking it.
- The difficulty director rates damage and hits on their real scale.

### Fixed

- Shots and blows no longer go through walls.
- A full bag no longer swallows bought or found items.
- The player can be hurt again in the run after a death.
- The game stands still while a window is open.
