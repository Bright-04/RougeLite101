using System;
using NUnit.Framework;
using UnityEngine;

public class ShopTests
{
    private GameObject playerObject;
    private PlayerMoney money;
    private ConsumableItemSO potion;
    private ConsumableItemSO elixir;
    private ShopInventorySO shop;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("TestPlayer");
        money = playerObject.AddComponent<PlayerMoney>();
        money.SetGold(1000);
        potion = TestItems.Consumable("potion", maxStack: 10, buyPrice: 100, sellPrice: 50);
        elixir = TestItems.Consumable("elixir", maxStack: 10, buyPrice: 300, sellPrice: 150);
        shop = TestItems.Shop(potion, elixir);
    }

    [TearDown]
    public void TearDown() => UnityEngine.Object.DestroyImmediate(playerObject);

    [Test]
    public void Buy_Success_MovesGoldStockAndItem()
    {
        InventorySO bag = TestItems.Bag(1);

        Assert.AreEqual(PurchaseResult.Success, ShopTransaction.TryBuy(shop, 0, 3, money, bag));
        Assert.AreEqual(700, money.Gold);
        Assert.AreEqual(96, shop.GetItemAt(0).CurrentStock);
        Assert.AreEqual(3, bag.GetItemAt(0).quantity);
    }

    [Test]
    public void Buy_WithFullBag_ChangesNothing()
    {
        InventorySO bag = TestItems.Bag(1);
        bag.SetItemAt(0, potion, 8);

        AssertRefused(PurchaseResult.NoRoom, bag, amount: 3);
        Assert.AreEqual(8, bag.GetItemAt(0).quantity);
    }

    [Test]
    public void Buy_WithoutEnoughGold_ChangesNothing()
    {
        money.SetGold(299);
        InventorySO bag = TestItems.Bag(1);

        Assert.AreEqual(PurchaseResult.NotEnoughGold, ShopTransaction.TryBuy(shop, 0, 3, money, bag));
        Assert.AreEqual(299, money.Gold);
        Assert.AreEqual(99, shop.GetItemAt(0).CurrentStock);
        Assert.IsTrue(bag.GetItemAt(0).IsEmpty);
    }

    [Test]
    public void Buy_MoreThanInStock_ChangesNothing()
    {
        shop.GetItemAt(0).CurrentStock = 2;
        Assert.AreEqual(PurchaseResult.OutOfStock, ShopTransaction.TryBuy(shop, 0, 3, money, TestItems.Bag(1)));
        Assert.AreEqual(1000, money.Gold);
    }

    [Test]
    public void Buy_ZeroAmount_IsInvalid()
    {
        AssertRefused(PurchaseResult.Invalid, TestItems.Bag(1), amount: 0);
        Assert.AreEqual(PurchaseResult.Invalid, ShopTransaction.TryBuy(shop, 5, 1, money, TestItems.Bag(1)));
    }

    [Test]
    public void Sell_UsesPositionInTheList_NotTheSlot()
    {
        InventorySO bag = TestItems.Bag(5);
        bag.SetItemAt(1, potion, 4);
        bag.SetItemAt(4, elixir, 2);

        Assert.IsTrue(ShopTransaction.TrySell(bag, 1, 1, money));
        Assert.AreEqual(1150, money.Gold);
        Assert.AreEqual(1, bag.GetItemAt(4).quantity);
        Assert.AreEqual(4, bag.GetItemAt(1).quantity);
    }

    [Test]
    public void Sell_PastTheEnd_ReturnsFalse()
    {
        InventorySO bag = TestItems.Bag(5);
        bag.SetItemAt(1, potion, 4);

        Assert.IsFalse(ShopTransaction.TrySell(bag, 1, 1, money));
        Assert.IsFalse(ShopTransaction.TrySell(bag, -1, 1, money));
        Assert.IsFalse(ShopTransaction.TrySell(bag, 0, 0, money));
        Assert.AreEqual(1000, money.Gold);
    }

    [Test]
    public void Restock_AfterAYear_RestocksOnceAndSchedulesFromNow()
    {
        DateTime start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        shop.StartFresh(start);
        shop.GetItemAt(0).CurrentStock = 0;
        int restocks = 0;
        shop.OnShopInventoryUpdated += _ => restocks++;

        DateTime later = start.AddYears(1);
        shop.CheckRestock(later);

        Assert.AreEqual(99, shop.GetItemAt(0).CurrentStock);
        Assert.AreEqual(1, restocks);
        Assert.AreEqual(later.AddMinutes(1), shop.NextRestockTime);
    }

    [Test]
    public void Restock_WhenTheClockWentBack_DoesNotWaitForever()
    {
        DateTime start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        shop.StartFresh(start);

        DateTime earlier = start.AddYears(-1);
        shop.CheckRestock(earlier);

        Assert.AreEqual(earlier.AddMinutes(1), shop.NextRestockTime);
    }

    [Test]
    public void LoadFromData_MatchesByItemId()
    {
        ShopSaveData data = new ShopSaveData { nextRestockTicks = DateTime.UtcNow.AddSeconds(50).Ticks };
        data.items.Add(new ShopItemSaveData { itemId = "elixir", currentStock = 5 });
        data.items.Add(new ShopItemSaveData { itemId = "potion", currentStock = 7 });

        shop.LoadFromData(data);

        Assert.AreEqual(7, shop.GetItemAt(0).CurrentStock);
        Assert.AreEqual(5, shop.GetItemAt(1).CurrentStock);
    }

    private void AssertRefused(PurchaseResult expected, InventorySO bag, int amount)
    {
        Assert.AreEqual(expected, ShopTransaction.TryBuy(shop, 0, amount, money, bag));
        Assert.AreEqual(1000, money.Gold);
        Assert.AreEqual(99, shop.GetItemAt(0).CurrentStock);
    }
}
