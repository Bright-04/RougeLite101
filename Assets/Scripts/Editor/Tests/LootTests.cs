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
        LootTableSO table = ChestLoot();
        foreach (Rarity rarity in new[] { Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic, Rarity.Legendary })
        {
            Assert.AreEqual(rarity, table.Pick(rarity, 0f, 0f).Rarity);
            Assert.AreEqual(rarity, table.Pick(rarity, 1f, 1f).Rarity);
        }

        Assert.AreEqual(Rarity.Legendary, table.Pick(Rarity.Mythical, 0.5f, 0.5f).Rarity);
    }

    [TestCase(Rarity.Common, 0.59f, true)]
    [TestCase(Rarity.Common, 0.61f, false)]
    [TestCase(Rarity.Epic, 0.59f, true)]
    [TestCase(Rarity.Epic, 0.61f, false)]
    [TestCase(Rarity.Legendary, 0.61f, true)]
    public void Table_GivesWeaponsAndArmor(Rarity rarity, float kindRoll, bool isWeapon)
    {
        Assert.AreEqual(isWeapon, ChestLoot().Pick(rarity, kindRoll, 0.5f) is WeaponDefinitionSO);
    }

    [Test]
    public void EveryWeapon_IsInTheChests()
    {
        CollectionAssert.IsSubsetOf(AllWeapons(), ChestLoot().Items);
    }

    [Test]
    public void RarerWeapons_CostMoreAndHitHarder()
    {
        int[] prices = { 100, 250, 600, 1500, 4000 };
        foreach (WeaponDefinitionSO weapon in AllWeapons())
        {
            Assert.AreEqual(prices[(int)weapon.Rarity], weapon.BuyPrice, weapon.name);
            Assert.AreEqual(weapon.BuyPrice / 2, weapon.SellPrice, weapon.name);
        }

        float[] averages = AllWeapons().GroupBy(weapon => weapon.Rarity).OrderBy(group => group.Key).Select(group => group.Average(DamagePerSecond)).ToArray();
        Assert.AreEqual(prices.Length, averages.Length);
        CollectionAssert.IsOrdered(averages);
    }

    [Test]
    public void NoWeapon_IsFarStrongerThanOthersOfItsRarity()
    {
        // The player's attack damage at level 1 gives every weapon 8 damage per second more.
        foreach (IGrouping<Rarity, WeaponDefinitionSO> group in AllWeapons().GroupBy(weapon => weapon.Rarity))
        {
            float average = group.Average(DamagePerSecond) + 8f;
            foreach (WeaponDefinitionSO weapon in group)
            {
                Assert.Less(DamagePerSecond(weapon) + 8f, average * 1.5f, weapon.name);
            }
        }
    }

    private static float DamagePerSecond(WeaponDefinitionSO weapon) =>
        weapon.Damage * (weapon.IsMeleeAttack ? 1 : weapon.ProjectileCount) / weapon.Cooldown;

    private static LootTableSO ChestLoot() =>
        AssetDatabase.LoadAssetAtPath<LootTableSO>("Assets/ScriptableObjects/InventoryItems/ChestLoot.asset");

    private static WeaponDefinitionSO[] AllWeapons() => AssetDatabase.FindAssets("t:WeaponDefinitionSO")
        .Select(guid => AssetDatabase.LoadAssetAtPath<WeaponDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid)))
        .ToArray();
}
