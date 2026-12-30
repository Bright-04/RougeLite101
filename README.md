# RougeLite101

![RL101-MainPreview](./Documentation/Images/RL101-MainPreview.png)

A 2D top-down roguelite made with Unity. The game watches how well you fight and makes the next rooms easier or harder.

It started as the graduation thesis project *Top-Down Roguelite Game Featuring AI-Driven Adaptive Difficulty Scaling* (instructor: Prof. Hoàng Văn Dũng) and is still in development. Expect unfinished parts.

## The game

- A run has 15 floors in two themes, Forest and Dark Fantasy. Every floor is generated, and every fifth floor is a boss fight.
- Rooms lock until all enemies are dead. Side rooms hold a chest or a blessing.
- Fight with swords, spears, bows, staffs and other weapons, two at a time, and three spells.
- Find or buy equipment in the shop in the hub. Bag, gold, level and equipment are kept after a run.
- After each room the director rates your fight and changes the number, health, damage and speed of the enemies that follow.

## Controls

| Keyboard and mouse | Gamepad | Action |
|---|---|---|
| `W` `A` `S` `D` | Left stick | Move |
| Mouse | Right stick | Aim |
| `Space` | `B` | Dash |
| Left mouse button | `RT` | Attack |
| `1` `2` `3` | `X` `Y` `LB` | Cast a spell |
| `F` | `A` | Interact |
| `Q` | `RB` | Swap weapon |
| `E` | View | Inventory |
| `Tab` | D-pad up | Stats |
| `Esc` | Menu | Pause |

In windows the gamepad moves with the left stick or the D-pad, `A` chooses and `B` goes back.

## Run it

Released builds are on the [releases page](https://github.com/Bright-04/RougeLite101/releases/latest).

To run it from the source, open the project with Unity `6000.3.13f1`, open `Assets/Scenes/MainMenu.unity` and press Play. The tests are in the Test Runner window under EditMode.

## Documentation

- [Architecture](./Documentation/Architecture.md): who owns what, main flows, rules
- [Dungeon Floors](./Documentation/Dungeon_Floors.md): how floors are made and changed
- [Releasing](./Documentation/Releasing.md): how a new version is published
- [Art sources](./Documentation/Art_Sources.md): where the pictures come from, still incomplete
- [Changelog](./CHANGELOG.md): what is new in each version

## License

The code is under the [MIT License](./LICENSE). It does not cover the artwork, which comes from different sources.
