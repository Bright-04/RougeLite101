using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>The items a chest can hold. How often each comes depends on its rarity.</summary>
[CreateAssetMenu(fileName = "NewLootTable", menuName = "Inventory/Loot Table")]
public class LootTableSO : ScriptableObject
{
    [SerializeField] private ItemSO[] items;
    [Tooltip("How often the item is a weapon, if the table has both weapons and other items of that rarity.")]
    [Range(0f, 1f)]
    [SerializeField] private float weaponChance = 0.6f;

    public IReadOnlyList<ItemSO> Items => items;

    /// <summary>An item of this rarity, or of the next lower one that the table has.</summary>
    /// <param name="kindRoll">From 0 to 1. A weapon comes when this is below the weapon chance.</param>
    /// <param name="itemRoll">From 0 to 1. Chooses between the items that are left.</param>
    public ItemSO Pick(Rarity rarity, float kindRoll, float itemRoll)
    {
        ItemSO[] affordable = items.Where(item => item.Rarity <= rarity).ToArray();
        ItemSO[] pool = affordable.Length > 0 ? affordable : items;
        Rarity best = affordable.Length > 0 ? pool.Max(item => item.Rarity) : pool.Min(item => item.Rarity);
        ItemSO[] candidates = pool.Where(item => item.Rarity == best).ToArray();
        ItemSO[] wantedKind = candidates.Where(item => item is WeaponDefinitionSO == kindRoll < weaponChance).ToArray();
        if (wantedKind.Length > 0)
        {
            candidates = wantedKind;
        }

        return candidates[Mathf.Min((int)(itemRoll * candidates.Length), candidates.Length - 1)];
    }
}
