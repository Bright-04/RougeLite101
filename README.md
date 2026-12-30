<div align="center">

![RougeLite101 on a laptop, with pictures of the forest, the bag and both bosses around it](./Documentation/Images/Mockup.png)

# RougeLite101

**A 2D top-down roguelite that watches how you fight and adapts to it.**

[![Unity](https://img.shields.io/badge/Unity-6000.3.13f1-black?logo=unity)](https://unity.com/releases/editor/archive)
[![Latest release](https://img.shields.io/github/v/release/Bright-04/RougeLite101?label=release)](https://github.com/Bright-04/RougeLite101/releases/latest)
[![Code license](https://img.shields.io/github/license/Bright-04/RougeLite101?label=code)](./LICENSE)

[Download](https://github.com/Bright-04/RougeLite101/releases/latest) · [Controls](#controls) · [Build from source](#build-from-source) · [Documentation](#documentation) · [Changelog](./CHANGELOG.md)

</div>

## About

Fight through 15 generated floors, beat the bosses and carry your loot back to the hub. After every room the game rates how well you fought and sets the strength of the enemies that follow, so a run stays tense without becoming hopeless.

## Features

- **New floors every run.** Each floor is planned from a seed, with a main path of fights and side rooms that hold a chest or a blessing.
- **Difficulty that follows you.** A director measures every room and adjusts the number, health, damage and speed of the enemies.
- **70 weapons and 16 pieces of armor.** Swords, spears, bows, staffs, pistols and more, in several rarities. You carry two weapons at a time.
- **Three spells.** Fireball, Lightning and Frost Nova grow with your ability power.
- **Two bosses.** The Slime King rules the Forest, Bnny waits in the Dark Fantasy floors.
- **Progress that stays.** Bag, gold, level and equipment are kept after a run, and the shop in the hub has new goods each time.
- **Keyboard and mouse or gamepad.** Hints on the screen follow the device in your hands.

## Screenshots

| | |
|:---:|:---:|
| ![Frost Nova in a forest room](./Documentation/Images/Forest.png) | ![Fight against skeletons](./Documentation/Images/DarkFantasy.png) |
| Forest | Dark Fantasy |
| ![The Slime King](./Documentation/Images/SlimeKing.png) | ![Bnny with a ring of shots](./Documentation/Images/Bnny.png) |
| The Slime King | Bnny |
| ![The bag with weapons and armor](./Documentation/Images/Bag.png) | ![The shop in the hub](./Documentation/Images/Shop.png) |
| Bag and equipment | Shop |

## How the difficulty adapts

```mermaid
flowchart LR
    A[Fight in a room] --> B[Record damage, hits,<br>kills and time]
    B --> C[Score from 0 to 100]
    C --> D{Director}
    D --> E[Assist]
    D --> F[Balanced]
    D --> G[Challenge]
    E & F & G --> H[Enemies of the next room]
    H --> A
```

The director works with rules, not with a trained model. The same record always gives the same score. Enemies also grow from floor to floor, and bosses follow the director less than other enemies do.

## Controls

| Action | Keyboard and mouse | Gamepad |
|---|---|---|
| Move | `W` `A` `S` `D` | Left stick |
| Aim | Mouse | Right stick |
| Attack | Left mouse button | `RT` |
| Dash | `Space` | `B` |
| Cast a spell | `1` `2` `3` | `X` `Y` `LB` |
| Interact | `F` | `A` |
| Swap weapon | `Q` | `RB` |
| Inventory | `E` | View |
| Stats | `Tab` | D-pad up |
| Pause | `Esc` | Menu |

In windows the gamepad moves with the left stick or the D-pad, `A` chooses and `B` goes back.

## Download

Builds for Windows are on the [releases page](https://github.com/Bright-04/RougeLite101/releases/latest). The source can be newer than the latest build. The [changelog](./CHANGELOG.md) lists what each version contains.

## Build from source

1. Install Unity `6000.3.13f1` with Unity Hub.
2. Clone the repository and open the folder as a project:

   ```bash
   git clone https://github.com/Bright-04/RougeLite101.git
   ```

3. Open `Assets/Scenes/MainMenu.unity` and press Play.

To build the game, choose **File > Build Profiles > Windows > Build**. The automated tests are in **Window > General > Test Runner** under EditMode.

## Documentation

| Document | Content |
|---|---|
| [Architecture](./Documentation/Architecture.md) | Systems, main flows and rules of the code |
| [Dungeon Floors](./Documentation/Dungeon_Floors.md) | How floors are generated and how to change them |
| [Releasing](./Documentation/Releasing.md) | How a new version is built and published |
| [Art Sources](./Documentation/Art_Sources.md) | Where the artwork comes from |

Made with Unity 6, the Universal Render Pipeline (2D) and the Input System.

## Credits

RougeLite101 began as the graduation thesis *Top-Down Roguelite Game Featuring AI-Driven Adaptive Difficulty Scaling* by Bùi Nguyễn An Khang, Nguyễn Nhật Quang and Hà Quốc Tiến, supervised by Prof. Hoàng Văn Dũng. The thesis is complete. [Bright-04](https://github.com/Bright-04) continues the game.

## License

The code is under the [MIT License](./LICENSE). The artwork is not covered by it and comes from several sources, listed in [Art Sources](./Documentation/Art_Sources.md).
