# Phase 1, Batch 3: Numbers Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Damage, crits, blessings and adaptive difficulty do what the game says they do, and the code behind them has one place per rule.

**Architecture:** Stat numbers live in a plain `StatSheet` owned by `PlayerStats`. All player attacks go through `PlayerDamage`; all enemy attacks go through `EnemyDamage`. Skeletons and tribals share one ranged AI, and every enemy projectile shares one hitbox and one mover.

**Tech Stack:** Unity 6000.3.13f1, C#, Unity Test Framework (EditMode, `Assets/Scripts/Editor/Tests/`)

**Spec:** `docs/superpowers/specs/2026-12-27-phase-1-stable-design.md`

## Global Constraints

- Crit chance is between 0% and 100%; a total of zero or less means 0%. Crit damage is never below 1x.
- War blessing: +20% crit chance and +0.5x crit damage. Its other values stay.
- Weapons: weapon damage + attack damage, then crit. Spells: spell damage + ability power, no crit.
- Enemy hits use their own damage. The 25 damage floor and the 8x and 4x score multipliers are removed.
- HP regen stays off, and the HP regen per level goes. Stamina goes everywhere.
- Boss health and damage adapt between 0.8x and 1.25x.
- Script GUIDs stay with the class that takes over the job, so prefabs keep their references.
- One commit per task or smaller. Never commit `Packages/manifest.json` or `ProjectSettings/`.

## Review Focus

- Loading a save made before this batch: level and experience survive, removed fields are ignored.
- Removing armor after a blessing: bonuses return to the exact earlier value.
- Several level-ups from one kill: every level counts and leftover experience is kept.
- A hit during invulnerability: no damage, no knockback and no flash.
- A projectile that touches two player colliders: it hurts once.

---

### Task 1: Stat sheet

**Files:** Create `Player/Stats/StatType.cs`, `StatValues.cs`, `StatSheet.cs`; test `StatSheetTests.cs`.

**Produces:** `enum StatType`; `StatValues` with `float this[StatType]`; `StatSheet` with `Get(StatType)`, `AddBonus(StatType, float)`, `ClearBonuses()`, `Level`, `Experience`, `ExperienceToNextLevel`, `GainExperience(float)`, `SetProgress(int level, float experience)`.

- [ ] Tests: crit chance limits, crit damage floor, bonus add and remove, growth per level, several level-ups at once, set progress.
- [ ] Implement. A stat is `base + growth * level + bonus`, then limited. Only level and experience are progress; the stats themselves follow from them.
- [ ] Commit.

### Task 2: PlayerStats on the sheet, stamina removed

**Files:** Modify `PlayerStats`, `PlayerStatsData`, `StatsMenuUI`, `PlayerBarsUI`, `PlayerMovement`, `EnemyHealth` and other callers, `Player.prefab`, `Canvas_UI.prefab`, `GameHome.unity` (stale overrides). Delete `ExpManager`. Replace eight modifier scripts with `StatBonusModifierSO` and `RestoreModifierSO`.

**Produces:** `PlayerStats.Get(StatType)`, `AddBonus`, `CurrentHealth`, `CurrentMana`, `GainExperience`, `bool TakeDamage(float)` (true if it hurt).

- [ ] Tests: modifier assets change the right stat, War blessing gives 30% and 2.0x, movement follows the stat, save round trip keeps level.
- [ ] Implement, migrate the assets, commit in small steps.

### Task 3: Player damage

**Files:** Create `Combat/Damage/PlayerDamage.cs`; modify `MeleeWeapon`, `DamageSource`, `ProjectileWeapon`, `SpellCaster`, `FireballSpell`, `LightningSpell`, `WeaponProjectile`; test `PlayerDamageTests.cs`.

**Produces:** `PlayerDamage.Weapon(float, StatSheet, float roll)`, `PlayerDamage.Spell(float, StatSheet)`.

- [ ] Tests, then implement, then commit. `Spell` assets become the only source of spell damage. They take the values the prefabs apply today, except where the prefab was never tuned.

### Task 4: Enemy damage and projectiles

**Files:** Create `EnemyDamage`, `EnemyHitbox`, `EnemyProjectile`; remove the projectile scripts they replace; migrate projectile prefabs; add `BatFireball.prefab`; test `EnemyDamageTests.cs`.

**Produces:** `EnemyDamage.Hit(GameObject target, float damage, bool isBoss, Transform source, float knockback)`, `EnemyProjectile.Launch(Vector2 direction, float speed)`.

- [ ] Tests: no 25 floor, boss limits, one hit per projectile, nothing happens while invulnerable, all projectile prefabs are complete.
- [ ] Implement, migrate, commit. Bnny's slash starts hurting the player.

### Task 5: One ranged AI for skeletons and tribals

**Files:** Create `Enemies/Ranged/` with `RangedEnemyAI`, `EnemyAttack`, `ArrowRainAttack`, `RadialShotAttack`, `AimedShotAttack`, `EnemyAimArm`; migrate four prefabs; remove `Skeleton/` and `Tribal/`.

- [ ] Test that all four prefabs have one AI, one attack and their references. Implement, migrate, commit.

### Task 6: Director

**Files:** Modify `AIDirector`, `DdaDifficultyProfile`, `DdaScoreCalculator`, `DdaRuntimeModifiers`; delete `RuntimeCombatData`; test `DirectorTests.cs`.

- [ ] Tests: losing 12.5% of max health is not the worst rating, two hits are not the worst rating, the first room's result survives the Director's first frame. Implement, commit.

### Task 7: Slime AI

**Files:** Split `SlimeAI` into `SlimeBehaviorProfile`, `SlimeSenses`, `SlimeMovement` and `SlimeAI`. Prefab profile values stay.

- [ ] Test that the four slime prefabs keep their profile values. Implement, commit.

### Task 8: Checks

- [ ] Play: every enemy attacks and hurts for its own damage, blessing, level-up, save and restart, full run to the floor 15 win and a new run, pause, each difficulty profile against a boss.
- [ ] Standalone Windows build: menu, hub, dungeon, die, return, take damage in a second run.
