using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class EquipmentManagerTests
{
    private const string SwordPath = "Assets/ScriptableObjects/Weapons/Definitions/iron_sword.asset";
    private const string BonusPath = "Assets/ScriptableObjects/Buff/StatModifierSO/MaxHealthModifier.asset";

    private GameObject player;
    private WeaponDefinitionSO sword;
    private PlayerStats stats;
    private EquipmentManager equipment;

    [SetUp]
    public void CreatePlayer()
    {
        sword = Object.Instantiate(AssetDatabase.LoadAssetAtPath<WeaponDefinitionSO>(SwordPath));
        sword.modifiersData.Add(new ModifierData { statModifier = AssetDatabase.LoadAssetAtPath<PlayerStatModifierSO>(BonusPath), value = 10f });

        player = new GameObject("Player");
        stats = player.AddComponent<PlayerStats>();
        equipment = player.AddComponent<EquipmentManager>();

        GameObject arm = new GameObject("WeaponHolder");
        arm.transform.SetParent(player.transform);

        SerializedObject fields = new SerializedObject(equipment);
        fields.FindProperty("holder").objectReferenceValue = arm.AddComponent<WeaponHolder>();
        fields.FindProperty("startingMainWeapon").objectReferenceValue = sword;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    [TearDown]
    public void DestroyPlayer()
    {
        Object.DestroyImmediate(player);
        Object.DestroyImmediate(sword);
    }

    [Test]
    public void StartingWeapon_GivesItsBonus()
    {
        float[] before = AllStats();

        equipment.EquipStartingWeapons();

        CollectionAssert.AreNotEqual(before, AllStats());
    }

    [Test]
    public void RebuildingBonuses_GivesTheSameStats()
    {
        equipment.EquipStartingWeapons();
        float[] equipped = AllStats();

        stats.Sheet.ClearBonuses();
        equipment.ReapplyWeaponBuffs();

        CollectionAssert.AreEqual(equipped, AllStats());
    }

    private float[] AllStats()
    {
        return Enum.GetValues(typeof(StatType)).Cast<StatType>().Select(stats.Get).ToArray();
    }
}
