using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class LootTests
{
    private static ArmorDefinitionSO[] AllArmor() => AssetDatabase.FindAssets("t:ArmorDefinitionSO")
        .Select(guid => AssetDatabase.LoadAssetAtPath<ArmorDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid)))
        .ToArray();

    [Test]
    public void EveryArmor_HasABonus()
    {
        string[] useless = AllArmor()
            .Where(armor => !armor.modifiersData.Any(data => data.statModifier != null && data.value > 0f))
            .Select(armor => armor.name)
            .ToArray();
        Assert.IsEmpty(useless, string.Join(", ", useless));
    }

    [Test]
    public void EveryChest_CanHoldEveryArmor([Values("Chest", "Chest 1", "Chest 2")] string prefab)
    {
        Chest chest = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Construction/Chest/{prefab}.prefab").GetComponentInChildren<Chest>();
        CollectionAssert.IsSubsetOf(AllArmor(), chest.Loot.Items);
        CollectionAssert.AllItemsAreNotNull(chest.Loot.Items);
    }

    [TestCase(ChestTier.Tier1, 0f, Rarity.Common)]
    [TestCase(ChestTier.Tier1, 0.51f, Rarity.Uncommon)]
    [TestCase(ChestTier.Tier1, 0.94f, Rarity.Rare)]
    [TestCase(ChestTier.Tier1, 0.99f, Rarity.Epic)]
    [TestCase(ChestTier.Tier1, 1f, Rarity.Legendary)]
    [TestCase(ChestTier.Tier3, 0.21f, Rarity.Uncommon)]
    [TestCase(ChestTier.Tier3, 0.9f, Rarity.Epic)]
    public void ChestRoll_GivesTheWrittenRarity(ChestTier tier, float roll, Rarity expected)
    {
        Assert.AreEqual(expected, Chest.RarityFor(tier, roll));
    }

    [Test]
    public void Table_GivesTheNextLowerRarity_IfItHasNone()
    {
        LootTableSO table = AssetDatabase.LoadAssetAtPath<LootTableSO>("Assets/ScriptableObjects/InventoryItems/ChestLoot.asset");
        foreach (Rarity rarity in new[] { Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic })
        {
            Assert.AreEqual(rarity, table.Pick(rarity, 0f).Rarity);
            Assert.AreEqual(rarity, table.Pick(rarity, 1f).Rarity);
        }

        Assert.AreEqual(table.Items.Max(item => item.Rarity), table.Pick(Rarity.Mythical, 0.5f).Rarity);
    }
}
