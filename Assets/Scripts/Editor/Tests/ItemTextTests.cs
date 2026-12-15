using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class ItemTextTests
{
    [TestCase(StatType.CritChance, 0.2f, "+20% Crit chance")]
    [TestCase(StatType.MaxHealth, -50f, "-50 Health")]
    [TestCase(StatType.ManaRegen, 1.5f, "+1.5 Mana per second")]
    public void Bonus_IsWrittenWithSignAndUnit(StatType stat, float amount, string expected)
    {
        Assert.AreEqual(expected, StatText.BonusOf(stat, amount));
    }

    [Test]
    public void EveryItem_HasATextWithoutItsNameTwice()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:ItemSO"))
        {
            ItemSO item = AssetDatabase.LoadAssetAtPath<ItemSO>(AssetDatabase.GUIDToAssetPath(guid));
            string text = item.DescribeWithModifiers();
            Assert.IsNotEmpty(text, item.name);
            Assert.AreNotEqual(item.Name.Trim().ToLowerInvariant(), text.Split('\n')[0].Trim().ToLowerInvariant(), item.name);
        }
    }

    [Test]
    public void Weapon_TellsItsDamage()
    {
        WeaponDefinitionSO sword = AssetDatabase.LoadAssetAtPath<WeaponDefinitionSO>("Assets/ScriptableObjects/Weapons/Definitions/wooden_sword.asset");
        StringAssert.Contains($"{sword.Damage} Damage", sword.DescribeWithModifiers());
    }

    [Test]
    public void EveryWeapon_HasItsOwnText()
    {
        List<string> texts = AssetDatabase.FindAssets("t:WeaponDefinitionSO")
            .Select(guid => AssetDatabase.LoadAssetAtPath<WeaponDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid)).Description)
            .ToList();

        CollectionAssert.AllItemsAreUnique(texts);
        Assert.IsEmpty(texts.Where(text => text.Contains(" tier ")));
    }
}
