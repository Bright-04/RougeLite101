# Phase 1, Batch 1: Run Loop Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A player can die, win, pause and return to the hub any number of times, and the HUD and result screen show the truth.

**Architecture:** Fix in place. `PlayerStats.RestoreForHub()` becomes the only way back to a healthy player, and a small static `GamePause` becomes the only code that writes `Time.timeScale`. UI changes are anchors, one panel scale and text.

**Tech Stack:** Unity 6000.3.13f1, C#, Unity Test Framework 1.6.0 (EditMode), Unity CLI for play checks.

**Spec:** `docs/superpowers/specs/2026-12-27-phase-1-stable-design.md`

## Global Constraints

- Preserve GUIDs and serialized references. No serialized field is renamed or removed in this batch.
- `team-final` and `main` stay untouched. Work on `fix/phase-1-stable`, local commits only, no push.
- `Packages/manifest.json` stays uncommitted.
- No attribution lines in commits.
- Back up saves before Play mode and restore them afterwards.
- Pause menu and inventory stop time. Shop and stats screens do not.

## Review Focus

- Quitting the game on the loss screen saves 0 HP: the next launch must load a player with full HP.
- Quitting to the hub from the pause menu must not leave time stopped.
- Dying while a buff is active must not carry the buff into the next run.
- Hitting an invulnerable boss must not move its health bar.
- Pause menu buttons must still react to the mouse while time is stopped.

---

### Task 1: The player recovers after every run

**Files:**
- Modify: `Assets/Scripts/Player/Runtime/PlayerStats.cs`, `Assets/Scripts/Run/Results/RunResultController.cs`, `Assets/Scripts/UI/RunResults/RunResultSceneController.cs`, `Assets/Scripts/UI/PauseMenu/PauseMenu.cs`, `Assets/Scripts/Dungeon/Runtime/DungeonManager.cs`
- Test: `Assets/Scripts/Editor/Tests/PlayerRecoveryTests.cs`

**Interfaces:**
- Produces: `public void PlayerStats.RestoreForHub()`. It clears `isDead`, rebuilds buffs, sets HP, mana and stamina to their maximums, and clears the invulnerability timer. It replaces `ResetStatsOnRespawn()`.

- [ ] **Step 1:** Write the failing tests:
  - `RestoreForHub_AfterDeath_PlayerIsAliveAndTakesDamage`: with `isDead` true and HP 0, after the call `IsDead` is false, HP equals `GetMaxHP()`, and `TakeDamage(10)` lowers HP.
  - `RestoreForHub_ClearsTemporaryBuffs`: after `BuffAttackDamage(20)`, the call returns attack damage to its base value.
  - `LoadFromData_WithZeroHp_RestoresFullHp`.
- [ ] **Step 2:** Run EditMode tests. Expected: they fail to compile because `RestoreForHub` is missing.
- [ ] **Step 3:** Implement. `Die()` sets `isDead` and clamps HP to 0, without healing or resetting telemetry. All hub returns call `RestoreForHub()`. `DungeonManager.Start` calls `DdaTelemetryService.Instance?.ResetTelemetry()` before generating the first floor.
- [ ] **Step 4:** Run EditMode tests. Expected: pass.
- [ ] **Step 5:** Commit `fix(player): restore the player on every return to the hub`.

### Task 2: Pause stops the game

**Files:**
- Create: `Assets/Scripts/Core/Runtime/GamePause.cs`
- Modify: `PauseMenu.cs`, `InventoryController.cs`, `RunResultController.cs`, `RunResultSceneController.cs`, `PlayerMovement.cs`, `Assets/Prefabs/Scenes Management/Canvas_UI.prefab` (three pause button Animators to Unscaled Time)
- Test: `Assets/Scripts/Editor/Tests/GamePauseTests.cs`

**Interfaces:**
- Produces: `public static class GamePause` with `bool IsPaused`, `void Request(object owner)`, `void Release(object owner)`, `void Clear()`. Time runs only when no owner holds a request. It clears itself on every scene load.

- [ ] **Step 1:** Write the failing tests:
  - `Request_StopsTime_ReleaseResumes`: `Time.timeScale` goes 1, 0, 1.
  - `TwoOwners_TimeResumesOnlyAfterBothRelease`.
  - `ReleaseByStranger_DoesNotResume`.
  - `Clear_ResumesTime`.
- [ ] **Step 2:** Run. Expected: compile failure.
- [ ] **Step 3:** Implement, and replace every direct `Time.timeScale` write. `PlayerMovement.Update` returns early while paused so the character doesn't turn.
- [ ] **Step 4:** Run. Expected: pass.
- [ ] **Step 5:** Commit `fix(ui): stop the game while the pause menu or inventory is open`.

### Task 3: Gold and boss health display the truth

**Files:**
- Modify: `PlayerMoney.cs`, `BossHealthBar.cs`, `SlimeKingHealth.cs`, `BnnyHealth.cs`
- Test: `Assets/Scripts/Editor/Tests/HudValueTests.cs`

**Interfaces:**
- Produces: `public void BossHealthBar.SetHealth(float current)`, replacing `UpdateHealthUI(float damage)`. Values below 0 show as 0.

- [ ] **Step 1:** Write the failing tests:
  - `LoadFromData_NotifiesGoldChanged`: loading 3200 raises `OnGoldChanged` with 3200.
  - `SlimeKing_InvulnerableHit_KeepsHealth`: public `CurrentHealth` is unchanged after a hit while invulnerable.
- [ ] **Step 2:** Run. Expected: failure.
- [ ] **Step 3:** Implement. Both bosses expose `public float CurrentHealth` and pass it to `SetHealth`.
- [ ] **Step 4:** Run. Expected: pass.
- [ ] **Step 5:** Commit `fix(ui): show real gold after loading and real boss health`.

### Task 4: Result screen

**Files:**
- Modify: `RunResultRules.cs`, `RunResultController.cs`, `EndGameResultUI.cs`, `Assets/Scenes/RunResultScene.unity`
- Test: `Assets/Scripts/Editor/Tests/RunResultSummaryTests.cs`

**Interfaces:**
- Produces: `BuildSummaryText(RunResultType resultType, int stars, PlayerStats playerStats, int floor)`.

- [ ] **Step 1:** Write the failing tests: a loss on floor 7 gives exactly `Reached floor 7`, and a win still contains `HP Remaining:`.
- [ ] **Step 2:** Run. Expected: compile failure.
- [ ] **Step 3:** Implement. The summary is visible with the prepared panels. When there is no Next button, Restart is centred. In the scene, `LosePanel` uses the same 2.5 scale as the win panels.
- [ ] **Step 4:** Run. Expected: pass.
- [ ] **Step 5:** Commit `fix(run-result): align the loss screen and show the floor reached`.

### Task 5: HUD anchoring

**Files:**
- Modify: `Canvas_UI.prefab`, `RunResultScene.unity`

- [ ] **Step 1:** Anchor `WeaponHUD` bottom right at (-261, 116.7) and `ArmourHUD` bottom left at (284, 164). At 1920x1080 nothing moves.
- [ ] **Step 2:** Capture the hub at 1280x720, 1920x1080, 1920x1200 and 2560x1080. Expected: every slot is fully on screen.
- [ ] **Step 3:** Commit `fix(ui): keep weapon and armor slots on screen at any aspect ratio`.

### Task 6: Play check

- [ ] Back up saves, then play: menu, hub, dungeon, die, return, take damage in a second run.
- [ ] Win from floor 15, return, start another run, take damage.
- [ ] Pause during a fight: enemy positions don't change over one second of real time, and resuming works.
- [ ] Quit to the hub from the pause menu: time runs.
- [ ] Zero console errors, no missing scripts or broken references. Restore saves.
