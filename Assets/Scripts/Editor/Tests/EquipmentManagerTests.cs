using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class EquipmentManagerTests
{
    private const string SwordPath = "Assets/ScriptableObjects/Weapons/Definitions/sword_basic.asset";

    private GameObject player;
    private PlayerStats stats;
    private EquipmentManager equipment;

    [SetUp]
    public void CreatePlayer()
    {
        player = new GameObject("Player");
        stats = player.AddComponent<PlayerStats>();
        equipment = player.AddComponent<EquipmentManager>();

        GameObject arm = new GameObject("WeaponHolder");
        arm.transform.SetParent(player.transform);

        SerializedObject fields = new SerializedObject(equipment);
        fields.FindProperty("holder").objectReferenceValue = arm.AddComponent<WeaponHolder>();
        fields.FindProperty("startingMainWeapon").objectReferenceValue = AssetDatabase.LoadAssetAtPath<WeaponDefinitionSO>(SwordPath);
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    [TearDown]
    public void DestroyPlayer()
    {
        Object.DestroyImmediate(player);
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
