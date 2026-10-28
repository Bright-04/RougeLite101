# Visual and UI Findings

What the owner pointed out on 2026-12-27, and what a check of the project found. This is the work list for phases 2 and 3, not a design. Rules for all of it: calm backgrounds with clear contrast, and art that is already in the project comes first.

## Weapon holding

The weapon floats at the character's face instead of the hand. Player and weapon need one design together (phase 2). Art to use: `Assets/Sprites/Player/Side animations/spr_player_right_attack.png` (7 frames, a sword is drawn into the later ones) and `Assets/Sprites/Weapons/weapons.png`.

## Shadows

Every character, chest and shrine has one. Standard for new ones: `Slime1_Idle_shadow_0`, or the wider frames `Slime1_Walk_shadow_4` and `_5`, as a child below the character.

## Animations

| Fault | Fix with what exists |
|---|---|
| Player, trees, skeletons and slimes are drawn 1.3 to 2 times coarser than the floor | Needs a closer camera, which shows less of a fight. Left as it is |

No art exists for: player death, hurt and death of bat, skeletons, tribals and bosses, views from above and below for all except the new slimes, a longer bat flight.

## UI

A complete, almost unused kit lies in `Assets/Sprites/UI/Rework` (panels, buttons, slots, bars, icons in one palette). It becomes the one style. Its dark brown parts suit the HUD, parchment only where text is read. Missing: a pixel font with Vietnamese letters for the credits, a boss bar frame, blessing cards.

Done since: all of the list below. Items 2 and 3 came last (damage numbers, bars above enemies that were hit, a window that shows a blessing before it is taken).

In order of effect on the player:

1. The HUD is louder than the fight: yellow frames, bright empty armor slots, pure red and blue bars.
2. No damage numbers, and no health bars on normal enemies (`EnemyHealthBar` exists but nothing uses it).
3. A blessing shows neither a choice nor its effect.
4. Seven different frame styles and the default font.
5. The shop cuts off the price and shows the main menu picture.
6. The boss bar is harsh, and its name leaves the screen on wide monitors.
7. The volume sliders do nothing, and the controls list misses interact, swap, inventory and dash.
8. Prompts stand at the top of the screen, far from the object.
9. Ultrawide screens break the boss bar, stats, options, prompt and the menu's Quit button.
10. "Restart" on the result screen returns to the hub.

Code to clean up on the way: `ShopBuyPanelUI` and `ShopSellPanelUI` are copies, `InventoryItemUI` and `ShopItemUI` nearly so, `PauseMenu.Quit` heals, saves and moves the player, and `RunResultScene` loads the whole HUD to show one panel.
