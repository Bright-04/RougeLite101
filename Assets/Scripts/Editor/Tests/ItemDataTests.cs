using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class ItemDataTests
{
    [Test]
    public void EveryItem_HasUniqueId()
    {
        List<ItemSO> items = LoadAll<ItemSO>();
        Assert.IsNotEmpty(items);

        string[] problems = items
            .GroupBy(item => item.ItemId)
            .Where(group => string.IsNullOrWhiteSpace(group.Key) || group.Count() > 1)
            .Select(group => $"'{group.Key}': {string.Join(", ", group.Select(item => item.name))}")
            .ToArray();
        Assert.IsEmpty(problems, string.Join("\n", problems));
    }

    [Test]
    public void EveryItem_IsInTheItemDatabase()
    {
        ItemDatabase database = LoadAll<ItemDatabase>().Single();
        database.Initialize();
        AssertNoneMissing(LoadAll<ItemSO>().Where(item => database.GetItem(item.ItemId) != item));
    }

    [Test]
    public void EveryArmor_IsInTheArmorRegistry()
    {
        HashSet<Object> registered = ReferencedBy(LoadAll<ArmorRegistry>().Single());
        AssertNoneMissing(LoadAll<ArmorDefinitionSO>().Where(armor => !registered.Contains(armor)));
    }

    [Test]
    public void EveryWeapon_IsInTheWeaponRegistry()
    {
        HashSet<Object> registered = ReferencedBy(LoadAll<WeaponRegistry>().Single());
        AssertNoneMissing(LoadAll<WeaponDefinitionSO>().Where(weapon => !registered.Contains(weapon)));
    }

    [Test]
    public void EveryWeapon_CanBeHeldAndUsed()
    {
        AssertNoneMissing(LoadAll<WeaponDefinitionSO>().Where(weapon =>
            weapon.ItemImage == null ||
            weapon.Hold == null ||
            weapon.WeaponPrefab == null ||
            weapon.WeaponPrefab.GetComponent<MeleeWeapon>() == null == weapon.IsMeleeAttack ||
            weapon.WeaponPrefab.GetComponent<ProjectileWeapon>() != null == weapon.IsMeleeAttack ||
            !weapon.IsMeleeAttack && (weapon.ProjectilePrefab == null || weapon.ProjectilePrefab.GetComponent<PlayerProjectile>() == null)));
    }

    [Test]
    public void NoWeapon_LooksLikeArmor()
    {
        HashSet<Sprite> armor = new HashSet<Sprite>(LoadAll<ArmorDefinitionSO>().Select(item => item.ItemImage));
        AssertNoneMissing(LoadAll<WeaponDefinitionSO>().Where(weapon => armor.Contains(weapon.ItemImage)));
    }

    private static void AssertNoneMissing(IEnumerable<ItemSO> missing)
    {
        string[] names = missing.Select(item => item.name).OrderBy(name => name).ToArray();
        Assert.IsEmpty(names, $"{names.Length} missing: {string.Join(", ", names)}");
    }

    private static List<T> LoadAll<T>() where T : Object
    {
        return AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { "Assets" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .Select(AssetDatabase.LoadAssetAtPath<T>)
            .Where(asset => asset != null)
            .ToList();
    }

    private static HashSet<Object> ReferencedBy(Object asset)
    {
        HashSet<Object> result = new HashSet<Object>();
        SerializedProperty property = new SerializedObject(asset).GetIterator();
        while (property.NextVisible(true))
        {
            if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue != null)
            {
                result.Add(property.objectReferenceValue);
            }
        }
        return result;
    }
}
