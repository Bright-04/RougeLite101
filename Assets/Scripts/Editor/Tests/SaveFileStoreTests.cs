using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SaveFileStoreTests
{
    private string folder;
    private SaveFileStore store;
    private GameObject playerObject;

    [SetUp]
    public void SetUp()
    {
        folder = Path.Combine(Path.GetTempPath(), "RougeLiteSaveTests-" + Guid.NewGuid().ToString("N"));
        store = new SaveFileStore(folder);
        playerObject = new GameObject("TestPlayer");
    }

    [TearDown]
    public void TearDown()
    {
        UnityEngine.Object.DestroyImmediate(playerObject);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        if (File.Exists(folder)) File.Delete(folder);
    }

    [Test]
    public void SaveThenLoad_ReturnsSameData()
    {
        ConsumableItemSO potion = TestItems.Consumable("potion");
        InventorySO bag = TestItems.Bag(5);
        bag.SetItemAt(3, potion, 7);

        GameSaveData data = CreateSave(3200);
        data.safeInventory = new InventorySaveData(bag);
        data.dungeonInventory = new InventorySaveData(TestItems.Bag(5));
        data.equipment.helmetArmorId = "helmet";
        data.hasHubPosition = true;
        playerObject.transform.position = new Vector3(1f, 2f, 0f);
        data.hubPosition = new GameHomePositionData(playerObject.transform.position);
        data.shops.Add(new ShopSaveData { shopId = "shop" });
        data.shops[0].items.Add(new ShopItemSaveData { itemId = "potion", currentStock = 4 });

        Assert.IsTrue(store.Save(data));
        GameSaveData loaded = store.Load();

        Assert.IsTrue(loaded.hasPlayer);
        Assert.AreEqual(3200, loaded.money.goldData);
        Assert.AreEqual(data.stats.level, loaded.stats.level);
        Assert.AreEqual(1, loaded.safeInventory.items.Count);
        Assert.AreEqual(3, loaded.safeInventory.items[0].slotIndex);
        Assert.AreEqual("potion", loaded.safeInventory.items[0].itemId);
        Assert.AreEqual(7, loaded.safeInventory.items[0].quantity);
        Assert.AreEqual(0, loaded.dungeonInventory.items.Count);
        Assert.AreEqual("helmet", loaded.equipment.helmetArmorId);
        Assert.AreEqual(2f, loaded.hubPosition.position[1]);
        Assert.AreEqual("shop", loaded.shops[0].shopId);
        Assert.AreEqual(4, loaded.shops[0].items[0].currentStock);
    }

    [Test]
    public void Load_WithNoFiles_ReturnsNull()
    {
        Assert.IsNull(store.Load());
    }

    [Test]
    public void Load_WithTruncatedFile_ReturnsBackup_AndKeepsDamagedFile()
    {
        store.Save(CreateSave(100));
        store.Save(CreateSave(200));
        string text = File.ReadAllText(store.SavePath);
        File.WriteAllText(store.SavePath, text.Substring(0, text.Length / 2));

        LogAssert.Expect(LogType.Error, new Regex("could not be read"));
        GameSaveData loaded = store.Load();

        Assert.AreEqual(100, loaded.money.goldData);
        Assert.AreEqual(1, Directory.GetFiles(folder, "save-v2.json.damaged-*").Length);
    }

    [Test]
    public void Load_WithBothFilesDamaged_ReturnsNull_AndKeepsBoth()
    {
        store.Save(CreateSave(100));
        store.Save(CreateSave(200));
        File.WriteAllText(store.SavePath, "");
        File.WriteAllText(store.BackupPath, "not json");

        LogAssert.Expect(LogType.Error, new Regex("could not be read"));
        LogAssert.Expect(LogType.Error, new Regex("could not be read"));

        Assert.IsNull(store.Load());
        Assert.AreEqual(2, Directory.GetFiles(folder, "*.damaged-*").Length);
    }

    [Test]
    public void Load_WithUnknownVersion_IsTreatedAsUnreadable()
    {
        GameSaveData data = CreateSave(100);
        data.version = 99;
        store.Save(data);

        LogAssert.Expect(LogType.Error, new Regex("could not be read"));
        Assert.IsNull(store.Load());
    }

    [Test]
    public void Save_WhenFolderCannotBeCreated_ReturnsFalseWithoutThrowing()
    {
        File.WriteAllText(folder, "a file is in the way");

        LogAssert.Expect(LogType.Error, new Regex("could not be saved"));
        Assert.IsFalse(store.Save(CreateSave(100)));
    }

    [Test]
    public void SaveWithoutPlayerStats_IsNotUsed()
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(store.SavePath, "{\"version\":2,\"hasPlayer\":true}");

        LogAssert.Expect(LogType.Error, new Regex("could not be read"));
        Assert.IsFalse(store.Load()?.hasPlayer ?? false);
    }

    [Test]
    public void LockedSave_IsNeverOverwritten()
    {
        store.Save(CreateSave(100));
        store.Save(CreateSave(200));

        using (new FileStream(store.SavePath, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            LogAssert.Expect(LogType.Error, new Regex("could not be read"));
            store.Load();
        }

        LogAssert.Expect(LogType.Error, new Regex("could not be saved"));
        Assert.IsFalse(store.Save(CreateSave(0)));
        Assert.AreEqual(0, Directory.GetFiles(folder, "*.damaged-*").Length);
        Assert.AreEqual(200, new SaveFileStore(folder).Load().money.goldData);
    }

    private GameSaveData CreateSave(int gold)
    {
        PlayerStats stats = GetOrAdd<PlayerStats>();
        PlayerMoney money = GetOrAdd<PlayerMoney>();
        money.SetGold(gold);

        return new GameSaveData
        {
            hasPlayer = true,
            stats = new PlayerStatsData(stats),
            money = new PlayerMoneySaveData(money),
            equipment = new EquipmentSaveData(GetOrAdd<EquipmentManager>(), GetOrAdd<ArmorController>())
        };
    }

    private T GetOrAdd<T>() where T : Component
    {
        T component = playerObject.GetComponent<T>();
        return component != null ? component : playerObject.AddComponent<T>();
    }
}
