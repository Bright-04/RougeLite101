using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>The items a chest can hold. How often each comes depends on its rarity.</summary>
[CreateAssetMenu(fileName = "NewLootTable", menuName = "Inventory/Loot Table")]
public class LootTableSO : ScriptableObject
{
    [SerializeField] private ItemSO[] items;

    public IReadOnlyList<ItemSO> Items => items;

    /// <summary>An item of this rarity, or of the next lower one that the table has.</summary>
    /// <param name="roll">From 0 to 1. Chooses between items of the same rarity.</param>
    public ItemSO Pick(Rarity rarity, float roll)
    {
        ItemSO[] affordable = items.Where(item => item.Rarity <= rarity).ToArray();
        ItemSO[] pool = affordable.Length > 0 ? affordable : items;
        Rarity best = affordable.Length > 0 ? pool.Max(item => item.Rarity) : pool.Min(item => item.Rarity);
        ItemSO[] candidates = pool.Where(item => item.Rarity == best).ToArray();
        return candidates[Mathf.Min((int)(roll * candidates.Length), candidates.Length - 1)];
    }
}
