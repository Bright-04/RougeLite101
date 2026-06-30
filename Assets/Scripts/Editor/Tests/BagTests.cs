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
        playerObject.AddComponent<PlayerStats>();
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
    public void Unequip_WithFullBag_KeepsArmorOn()
    {
        InventorySO bag = UseBag(1);
        ArmorDefinitionSO worn = TestItems.Helmet("worn");
        armor.Equip(worn);
        bag.SetItemAt(0, TestItems.Helmet("filler"), 1);

        Assert.IsFalse(armor.Unequip(ArmorType.Helmet));
        Assert.AreSame(worn, armor.Helmet);
    }

    [Test]
    public void Unequip_WithRoom_ReturnsArmorToBag()
    {
        InventorySO bag = UseBag(1);
        ArmorDefinitionSO worn = TestItems.Helmet("worn");
        armor.Equip(worn);

        Assert.IsTrue(armor.Unequip(ArmorType.Helmet));
        Assert.IsNull(armor.Helmet);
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

        inventory.PerformAction(0);

        Assert.AreSame(replacement, armor.Helmet);
        Assert.AreSame(worn, bag.GetItemAt(0).item);
    }

    [Test]
    public void FailedAction_PutsTheItemBack()
    {
        InventorySO bag = UseBag(1);
        WeaponDefinitionSO weapon = ScriptableObject.CreateInstance<WeaponDefinitionSO>();
        bag.SetItemAt(0, weapon, 1);

        // There is no EquipmentManager on the test player, so equipping a weapon fails.
        inventory.PerformAction(0);

        Assert.AreSame(weapon, bag.GetItemAt(0).item);
        Assert.AreEqual(1, bag.GetItemAt(0).quantity);
    }

    private InventorySO UseBag(int size)
    {
        InventorySO bag = TestItems.Bag(size);
        TestItems.SetPrivate(inventory, "CurrentInventoryData", bag);
        return bag;
    }
}
