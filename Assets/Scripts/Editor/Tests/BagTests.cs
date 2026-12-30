using NUnit.Framework;
using UnityEngine;

public class BagTests
{
    private GameObject playerObject;
    private InventoryController inventory;
    private ArmorController armor;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("TestPlayer");
        TestPlayer.AddTo(playerObject);
        inventory = playerObject.AddComponent<InventoryController>();
        armor = playerObject.AddComponent<ArmorController>();
        TestItems.SetPrivate(armor, "inventoryController", inventory);
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(playerObject);

    [Test]
    public void CanFit_CountsFreeSlotsAndRoomInStacks()
    {
        ConsumableItemSO potion = TestItems.Consumable("potion", maxStack: 10);
        InventorySO bag = TestItems.Bag(2);
        bag.SetItemAt(0, potion, 8);

        Assert.IsTrue(bag.CanFit(potion, 12));
        Assert.IsFalse(bag.CanFit(potion, 13));

        bag.SetItemAt(1, TestItems.Helmet("helmet"), 1);
        Assert.IsTrue(bag.CanFit(potion, 2));
        Assert.IsFalse(bag.CanFit(potion, 3));
        Assert.IsFalse(bag.CanFit(TestItems.Helmet("other"), 1));
    }

    [Test]
    public void AddItem_FillsStacksBeforeFreeSlotsAndReturnsTheRest()
    {
        ConsumableItemSO potion = TestItems.Consumable("potion", maxStack: 10);
        InventorySO bag = TestItems.Bag(3);
        bag.SetItemAt(0, TestItems.Helmet("helmet"), 1);
        bag.SetItemAt(2, potion, 8);

        Assert.AreEqual(0, bag.AddItem(potion, 5));
        Assert.AreEqual(3, bag.GetItemAt(1).quantity);
        Assert.AreEqual(10, bag.GetItemAt(2).quantity);

        Assert.AreEqual(4, bag.AddItem(potion, 11));
        Assert.AreEqual(1, bag.AddItem(TestItems.Helmet("other"), 1));
    }

    [Test]
    public void AddItem_PutsEveryArmorIntoItsOwnSlot()
    {
        ArmorDefinitionSO helmet = TestItems.Helmet("helmet");
        InventorySO bag = TestItems.Bag(2);

        Assert.AreEqual(1, bag.AddItem(helmet, 3));
        Assert.AreEqual(1, bag.GetItemAt(0).quantity);
        Assert.AreEqual(1, bag.GetItemAt(1).quantity);
    }

    [Test]
    public void Transfer_KeepsWhatDoesNotFit()
    {
        ConsumableItemSO potion = TestItems.Consumable("potion", maxStack: 10);
        InventorySO from = TestItems.Bag(2);
        InventorySO to = TestItems.Bag(1);
        from.SetItemAt(1, potion, 9);
        to.SetItemAt(0, potion, 6);

        from.TransferItemTo(to, 1, 1);
        Assert.AreEqual(8, from.GetItemAt(1).quantity);
        Assert.AreEqual(7, to.GetItemAt(0).quantity);

        from.TransferAllTo(to);
        Assert.AreEqual(5, from.GetItemAt(1).quantity);
        Assert.AreEqual(10, to.GetItemAt(0).quantity);
    }

    [Test]
    public void RemoveAndSwap_LeaveEmptySlotsEmpty()
    {
        ConsumableItemSO potion = TestItems.Consumable("potion");
        InventorySO bag = TestItems.Bag(2);
        bag.SetItemAt(0, potion, 3);

        bag.SwapItems(0, 1);
        Assert.IsTrue(bag.GetItemAt(0).IsEmpty);
        Assert.AreEqual(3, bag.GetItemAt(1).quantity);

        bag.RemoveItem(1, 2);
        Assert.AreEqual(1, bag.GetItemAt(1).quantity);
        bag.RemoveItem(1, 1);
        Assert.IsTrue(bag.GetItemAt(1).IsEmpty);
    }

    [Test]
    public void PickUpText_CountsRoomInStacks()
    {
        ConsumableItemSO potion = TestItems.Consumable("potion", maxStack: 10);
        InventorySO bag = UseBag(1);
        bag.SetItemAt(0, potion, 9);
        Item pickup = new GameObject("Pickup").AddComponent<Item>();
        try
        {
            pickup.InventoryItem = potion;
            StringAssert.Contains("Pick up", pickup.GetInteractionText(playerObject));

            bag.AddItem(potion, 1);
            StringAssert.DoesNotContain("Pick up", pickup.GetInteractionText(playerObject));
        }
        finally
        {
            Object.DestroyImmediate(pickup.gameObject);
        }
    }

    [Test]
    public void Unequip_WithFullBag_KeepsArmorOn()
    {
        InventorySO bag = UseBag(1);
        ArmorDefinitionSO worn = TestItems.Helmet("worn");
        armor.Equip(worn);
        bag.SetItemAt(0, TestItems.Helmet("filler"), 1);

        Assert.IsFalse(armor.Unequip(ArmorType.Helmet));
        Assert.AreSame(worn, armor.Get(ArmorType.Helmet));
    }

    [Test]
    public void Unequip_WithRoom_ReturnsArmorToBag()
    {
        InventorySO bag = UseBag(1);
        ArmorDefinitionSO worn = TestItems.Helmet("worn");
        armor.Equip(worn);

        Assert.IsTrue(armor.Unequip(ArmorType.Helmet));
        Assert.IsNull(armor.Get(ArmorType.Helmet));
        Assert.AreSame(worn, bag.GetItemAt(0).item);
    }

    [Test]
    public void EquipFromFullBag_ReturnsOldArmorToTheFreedSlot()
    {
        InventorySO bag = UseBag(1);
        ArmorDefinitionSO worn = TestItems.Helmet("worn");
        ArmorDefinitionSO replacement = TestItems.Helmet("replacement");
        armor.Equip(worn);
        bag.SetItemAt(0, replacement, 1);

        inventory.Use(bag, 0);

        Assert.AreSame(replacement, armor.Get(ArmorType.Helmet));
        Assert.AreSame(worn, bag.GetItemAt(0).item);
    }

    [Test]
    public void FailedAction_PutsTheItemBack()
    {
        InventorySO bag = UseBag(1);
        WeaponDefinitionSO weapon = ScriptableObject.CreateInstance<WeaponDefinitionSO>();
        bag.SetItemAt(0, weapon, 1);

        // There is no EquipmentManager on the test player, so equipping a weapon fails.
        inventory.Use(bag, 0);

        Assert.AreSame(weapon, bag.GetItemAt(0).item);
        Assert.AreEqual(1, bag.GetItemAt(0).quantity);
    }

    [Test]
    public void Armor_GivesItsBonusOnceAndTakesItBack()
    {
        UseBag(2);
        PlayerStats stats = playerObject.GetComponent<PlayerStats>();
        float bare = stats.MaxHealth;
        ArmorDefinitionSO light = HelmetWithHealth(10f);
        ArmorDefinitionSO heavy = HelmetWithHealth(30f);

        light.PerformAction(playerObject);
        Assert.AreEqual(bare + 10f, stats.MaxHealth);

        heavy.PerformAction(playerObject);
        Assert.AreEqual(bare + 30f, stats.MaxHealth);

        armor.Unequip(ArmorType.Helmet);
        Assert.AreEqual(bare, stats.MaxHealth);
    }

    [Test]
    public void LoadingStats_KeepsTheBonusOfWornArmor()
    {
        UseBag(1);
        PlayerStats stats = playerObject.GetComponent<PlayerStats>();
        TestItems.SetPrivate(stats, "armorController", armor);
        float bare = stats.MaxHealth;
        HelmetWithHealth(10f).PerformAction(playerObject);

        stats.LoadFromData(new PlayerStatsData(stats));
        Assert.AreEqual(bare + 10f, stats.MaxHealth);

        armor.Unequip(ArmorType.Helmet);
        Assert.AreEqual(bare, stats.MaxHealth);
    }

    private static ArmorDefinitionSO HelmetWithHealth(float amount)
    {
        ArmorDefinitionSO helmet = TestItems.Helmet($"health {amount}");
        StatBonusModifierSO bonus = ScriptableObject.CreateInstance<StatBonusModifierSO>();
        TestItems.SetPrivate(bonus, "stat", StatType.MaxHealth);
        helmet.modifiersData.Add(new ModifierData { statModifier = bonus, value = amount });
        return helmet;
    }

    private InventorySO UseBag(int size)
    {
        InventorySO bag = TestItems.Bag(size);
        TestItems.SetPrivate(inventory, "CurrentInventoryData", bag);
        return bag;
    }
}
