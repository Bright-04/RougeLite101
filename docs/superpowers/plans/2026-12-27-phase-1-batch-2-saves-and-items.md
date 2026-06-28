# Phase 1, Batch 2: Saves and Items Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Progress is saved safely, and nothing the player owns disappears.

**Architecture:** One `GameSaveData` object holds everything. `SaveFileStore` reads and writes it on disk with a backup, and `SaveSystem` keeps the current copy in memory so the player and the shops can each update their own part. Buying and selling move into `ShopTransaction`, which has no UI.

**Tech Stack:** Unity 6000.3.13f1, C#, JsonUtility, Unity Test Framework 1.6.0 (EditMode).

**Spec:** `docs/superpowers/specs/2026-12-27-phase-1-stable-design.md`

## Global Constraints

- One versioned JSON file, `GameSaves/save-v2.json`. Old `PlayerData/*.sav` and `v1/` files are never read, changed or deleted.
- An unreadable save is renamed and kept, never deleted.
- Preserve GUIDs and serialized references. No serialized field is renamed or removed.
- Local commits on `fix/phase-1-stable`, no push, no attribution lines, `Packages/manifest.json` stays uncommitted.
- Back up saves before Play mode and restore them afterwards.

## Review Focus

- Power loss halfway through a save: the file is cut short, and the game loads the previous save.
- Disk full or folder read-only: saving fails, the game logs it and keeps running.
- Swapping armor with a full bag: the old piece takes the slot the new one leaves.
- Taking armor off with a full bag: it stays on.
- Closing the game right after a purchase: gold, item and stock all agree on the next launch.

---

### Task 1: Save file

**Files:**
- Create: `Assets/Scripts/Save/Data/GameSaveData.cs`, `Assets/Scripts/Save/Runtime/SaveFileStore.cs`
- Test: `Assets/Scripts/Editor/Tests/SaveFileStoreTests.cs`

**Interfaces:**
- Produces: `GameSaveData` with `const int CurrentVersion = 2`, `int version`, `bool hasPlayer`, `PlayerStatsData stats`, `PlayerMoneySaveData money`, `SafeInventorySaveData safeInventory`, `DungeonInventorySaveData dungeonInventory`, `EquipmentSaveData equipment`, `bool hasHubPosition`, `GameHomePositionData hubPosition`, `List<ShopSaveData> shops`.
- Produces: `SaveFileStore(string directory)`, `bool Save(GameSaveData data)`, `GameSaveData Load()` (null when there is nothing to load), `string SavePath`, `string BackupPath`.

- [ ] **Step 1:** Write the failing tests, each in its own temporary folder:
  - `SaveThenLoad_ReturnsSameData`: gold, stats, bag slots, equipment, hub position and shop stock survive.
  - `Load_WithNoFiles_ReturnsNull`.
  - `Load_WithTruncatedFile_ReturnsBackup_AndKeepsDamagedFile`.
  - `Load_WithBothFilesDamaged_ReturnsNull_AndKeepsBoth`.
  - `Load_WithUnknownVersion_IsTreatedAsUnreadable`.
  - `Save_WhenFolderCannotBeCreated_ReturnsFalseWithoutThrowing`.
- [ ] **Step 2:** Run. Expected: compile failure.
- [ ] **Step 3:** Implement. Write `save-v2.json.tmp`, then swap it in with `File.Replace`, which moves the old file to `save-v2.backup.json`. Damaged files are renamed to `<name>.damaged-<UTC timestamp>`.
- [ ] **Step 4:** Run. Expected: pass.
- [ ] **Step 5:** Commit `feat(save): add a versioned save file with backup and recovery`.

### Task 2: Item database and bags

**Files:**
- Modify: `ItemDatabase.cs`, `ItemDatabase.asset`, `InventorySO.cs`, `InventoryController.cs`, `ArmorController.cs`
- Test: `Assets/Scripts/Editor/Tests/ItemDataTests.cs`, `Assets/Scripts/Editor/Tests/BagTests.cs`

**Interfaces:**
- Produces: `bool InventorySO.CanFit(ItemSO item, int quantity)`, `void InventoryController.ResetForNewGame()`, `bool ArmorController.Unequip(ArmorType type)` (false when the bag has no room).

- [ ] **Step 1:** Write the failing tests:
  - Every `ItemSO` asset has a non-empty, unique `ItemId` and is in the item database. Every armor and weapon is in its registry.
  - `CanFit` counts free slots and room left in stacks.
  - `Unequip_WithFullBag_KeepsArmorOn`.
  - `EquipFromFullBag_ReturnsOldArmorToTheFreedSlot`.
- [ ] **Step 2:** Run. Expected: failure, with the item database test naming 14 armor pieces.
- [ ] **Step 3:** Implement. Using an item removes it from its slot first and puts it back if the action fails.
- [ ] **Step 4:** Run. Expected: pass.
- [ ] **Step 5:** Commit `fix(inventory): register all armor and never lose items to a full bag`.

### Task 3: Shop

**Files:**
- Create: `Assets/Scripts/ShopSystem/Data/ShopTransaction.cs`
- Modify: `ShopController.cs`, `ShopInventorySO.cs`, `ShopUI.cs` (remove the `NUnit.Framework` import)
- Test: `Assets/Scripts/Editor/Tests/ShopTests.cs`

**Interfaces:**
- Produces: `enum PurchaseResult { Success, Invalid, OutOfStock, NotEnoughGold, NoRoom }`, `ShopTransaction.TryBuy(ShopInventorySO shop, int index, int amount, PlayerMoney money, InventorySO bag)`, `bool ShopTransaction.TrySell(InventorySO bag, int listIndex, int amount, PlayerMoney money)`, `void ShopInventorySO.CheckRestock(DateTime utcNow)`.

- [ ] **Step 1:** Write the failing tests:
  - `Buy_WithFullBag_ChangesNothing`: gold, stock and bag are unchanged and the result is `NoRoom`.
  - `Buy_Success_MovesGoldStockAndItem`, `Buy_WithoutEnoughGold_ChangesNothing`, `Buy_ZeroAmount_IsInvalid`.
  - `Sell_UsesPositionInTheList_NotTheSlot`: with a gap in the bag, the item shown is the item sold.
  - `Sell_PastTheEnd_ReturnsFalse`.
  - `Restock_AfterAYear_RestocksOnceAndSchedulesFromNow`.
  - `LoadFromData_MatchesByItemId`: stock saved in a different order lands on the right items.
- [ ] **Step 2:** Run. Expected: compile failure.
- [ ] **Step 3:** Implement. The item description shows `Not enough room in your bag.` or `Not enough gold.` when a purchase is refused.
- [ ] **Step 4:** Run. Expected: pass.
- [ ] **Step 5:** Commit `fix(shop): refuse purchases that do not fit and restock once`.

### Task 4: Switch the game to the new save

**Files:**
- Modify: `SaveSystem.cs`, `AutoSaveManager.cs`, `ShopManager.cs`, `ShopController.cs`, `EquipmentManager.cs`, `PlayerMoney.cs`

**Interfaces:**
- Consumes: Tasks 1 to 3.
- Produces: `SaveSystem.Current`, `bool SaveSystem.Write()`, `SaveSystem.StoreShop(ShopInventorySO shop)`, `SaveSystem.FindShop(string shopId)`, `PlayerMoney.ResetForNewGame()`, `EquipmentManager.EquipStartingWeapons()`.

- [ ] **Step 1:** Implement. With no saved player, a new game empties both bags, sets the starting gold, equips the two starting weapons and restores the player. A shop with no saved entry starts fully stocked. Buying and selling save the player and the shop together.
- [ ] **Step 2:** Run all tests. Expected: pass.
- [ ] **Step 3:** Commit `feat(save): store all progress in one save file`.

### Task 5: Play check

- [ ] Back up the save folder.
- [ ] New game: two weapons, empty bags, 500 gold, full stock.
- [ ] Equip armor, buy an item, leave Play mode, start again: armor, item, gold and stock are the same.
- [ ] Damage the save file on disk, start again: the backup loads and the damaged file is kept.
- [ ] Buy with a full bag: refused with the message, and gold is unchanged.
- [ ] Old `.sav` and `v1` files are byte-identical. Zero console errors. Restore the save folder.
