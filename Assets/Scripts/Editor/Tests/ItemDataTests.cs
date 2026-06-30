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
