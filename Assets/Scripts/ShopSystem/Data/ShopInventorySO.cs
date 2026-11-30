using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>What a shop can sell. What it has right now is in <see cref="ShopStock"/>.</summary>
[CreateAssetMenu(fileName = "ShopInventory", menuName = "Shop/Inventory")]
public class ShopInventorySO : ScriptableObject
{
    // Enough tries to find different items, even in a small table.
    private const int MaxTries = 200;

    [SerializeField] private string shopName;
    [Tooltip("Saves find the shop by this. Do not change it.")]
    [SerializeField] private string shopId;
    [TextArea]
    [SerializeField] private string greeting;

    [Header("Goods")]
    [Tooltip("In the shop after every run.")]
    [FormerlySerializedAs("items")]
    [SerializeField] private ShopItem[] always = Array.Empty<ShopItem>();
    [Tooltip("Some of these are in the shop, others after every run.")]
    [SerializeField] private LootTableSO equipment;
    [SerializeField] private int equipmentCount = 6;
    [Tooltip("The equipment is as rare as in a chest of this kind.")]
    [SerializeField] private ChestTier equipmentTier = ChestTier.Tier2;

    public string ShopName => shopName;
    public string ShopId => shopId;
    public string Greeting => greeting;

    /// <param name="roll">Gives a random number from 0 to 1.</param>
    public ShopStock CreateStock(Func<float> roll)
    {
        HashSet<ItemSO> chosen = new HashSet<ItemSO>();
        for (int i = 0; i < MaxTries && chosen.Count < equipmentCount; i++)
        {
            chosen.Add(equipment.Pick(Chest.RarityFor(equipmentTier, roll()), roll(), roll()));
        }

        IEnumerable<ShopItem> goods = always.Select(good => new ShopItem { item = good.item, stock = good.stock });
        return new ShopStock(goods.Concat(chosen.OrderBy(item => item.Rarity).Select(item => new ShopItem { item = item })));
    }

    /// <summary>The goods from a save. Items that the game no longer has are left out.</summary>
    public ShopStock LoadStock(ShopSaveData data)
    {
        ItemSO[] known = always.Select(good => good.item).Concat(equipment.Items).ToArray();
        return new ShopStock(data.items
            .Select(saved => new ShopItem
            {
                item = known.FirstOrDefault(item => item.ItemId == saved.itemId || item.FormerIds.Contains(saved.itemId)),
                stock = saved.currentStock
            })
            .Where(good => good.item != null));
    }
}
