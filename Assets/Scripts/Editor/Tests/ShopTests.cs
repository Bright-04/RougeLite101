using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class ShopTests
{
    private GameObject playerObject;
    private PlayerMoney money;
    private ConsumableItemSO potion;
    private ConsumableItemSO elixir;
    private ShopStock shop;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("TestPlayer");
        money = playerObject.AddComponent<PlayerMoney>();
        money.SetGold(1000);
        potion = TestItems.Consumable("potion", maxStack: 10, buyPrice: 100, sellPrice: 50);
        elixir = TestItems.Consumable("elixir", maxStack: 10, buyPrice: 300, sellPrice: 150);
        shop = TestItems.Shop(99, potion, elixir);
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(playerObject);

    [Test]
    public void Buy_Success_MovesGoldStockAndItem()
    {
        InventorySO bag = TestItems.Bag(1);

        Assert.AreEqual(PurchaseResult.Success, ShopTransaction.TryBuy(shop, 0, 3, money, bag));
        Assert.AreEqual(700, money.Gold);
        Assert.AreEqual(96, shop.Goods[0].stock);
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
        Assert.AreEqual(99, shop.Goods[0].stock);
        Assert.IsTrue(bag.GetItemAt(0).IsEmpty);
    }

    [Test]
    public void Buy_MoreThanInStock_ChangesNothing()
    {
        shop.Goods[0].stock = 2;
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
    public void NewGoods_ArePotionsAndDifferentEquipment()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            ShopItem[] goods = NewStock(seed).Goods.ToArray();
            Assert.AreEqual(8, goods.Select(good => good.item).Distinct().Count());
            Assert.IsTrue(goods.Take(2).All(good => good.item is ConsumableItemSO && good.stock == 5));
            Assert.IsTrue(goods.Skip(2).All(good => !(good.item is ConsumableItemSO) && good.stock == 1));
        }
    }

    [Test]
    public void NewGoods_AreAsRareAsPromised()
    {
        const int shops = 1000;
        int[] counts = new int[5];
        foreach (ShopItem good in Enumerable.Range(0, shops).SelectMany(seed => NewStock(seed).Goods.Skip(2)))
        {
            counts[(int)good.item.Rarity]++;
        }

        int[] percent = { 40, 30, 20, 9, 1 };
        for (int rarity = 0; rarity < percent.Length; rarity++)
        {
            Assert.AreEqual(percent[rarity], counts[rarity] * 100f / (shops * 6), 2f, ((Rarity)rarity).ToString());
        }
    }

    [Test]
    public void SavedGoods_ComeBackTheSame()
    {
        ShopStock before = NewStock(7);
        before.Goods[3].stock = 0;

        ShopStock after = HubShop.LoadStock(before.ToSaveData(HubShop.ShopId));

        CollectionAssert.AreEqual(before.Goods.Select(good => good.item), after.Goods.Select(good => good.item));
        CollectionAssert.AreEqual(before.Goods.Select(good => good.stock), after.Goods.Select(good => good.stock));
    }

    [Test]
    public void SavedGoods_FindReplacedItems_AndLeaveOutUnknownOnes()
    {
        ShopSaveData data = new ShopSaveData();
        data.items.Add(new ShopItemSaveData { itemId = "bow_basic", currentStock = 1 });
        data.items.Add(new ShopItemSaveData { itemId = "no_such_item", currentStock = 1 });

        Assert.AreEqual("wooden_bow", HubShop.LoadStock(data).Goods.Single().item.ItemId);
    }

    [Test]
    public void Potions_AreWorthTheirPrice()
    {
        foreach (ItemSO item in NewStock(0).Goods.Take(2).Select(good => good.item))
        {
            Assert.AreEqual(50, item.BuyPrice, item.name);
            Assert.AreEqual(25, item.SellPrice, item.name);
            StringAssert.Contains("Restores 50", item.DescribeWithModifiers());
        }
    }

    [TestCase("Enemies/Slime_Forest", 25)]
    [TestCase("Enemies/TribalArcher", 25)]
    [TestCase("Enemies/TribalMage", 25)]
    [TestCase("Enemies/Skeleton Archer", 30)]
    [TestCase("Enemies/SkeletonMage", 30)]
    [TestCase("Boss/SlimeKing", 300)]
    [TestCase("Boss/Bnny", 300)]
    public void HarderEnemies_GiveMoreGold(string enemy, int gold)
    {
        EnemyHealth health = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{enemy}.prefab").GetComponent<EnemyHealth>();
        Assert.AreEqual(gold, new SerializedObject(health).FindProperty("goldReward").intValue);
    }

    private static ShopInventorySO HubShop =>
        AssetDatabase.LoadAssetAtPath<ShopInventorySO>("Assets/ScriptableObjects/ShopItems/HubShop.asset");

    private static ShopStock NewStock(int seed)
    {
        System.Random random = new System.Random(seed);
        return HubShop.CreateStock(() => (float)random.NextDouble());
    }

    private void AssertRefused(PurchaseResult expected, InventorySO bag, int amount)
    {
        Assert.AreEqual(expected, ShopTransaction.TryBuy(shop, 0, amount, money, bag));
        Assert.AreEqual(1000, money.Gold);
        Assert.AreEqual(99, shop.Goods[0].stock);
    }
}
