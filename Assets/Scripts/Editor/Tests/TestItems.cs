using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>Builds throwaway items, bags and shops for tests.</summary>
public static class TestItems
{
    public static ConsumableItemSO Consumable(string id, int maxStack = 10, int buyPrice = 100, int sellPrice = 50)
    {
        ConsumableItemSO item = ScriptableObject.CreateInstance<ConsumableItemSO>();
        item.ItemId = id;
        item.Name = id;
        item.IsStackable = maxStack > 1;
        item.MaxStackSize = maxStack;
        Set(item, "<BuyPrice>k__BackingField", buyPrice);
        Set(item, "<SellPrice>k__BackingField", sellPrice);
        return item;
    }

    public static ArmorDefinitionSO Helmet(string id)
    {
        ArmorDefinitionSO armor = ScriptableObject.CreateInstance<ArmorDefinitionSO>();
        armor.ItemId = id;
        armor.Name = id;
        return armor;
    }

    public static InventorySO Bag(int size)
    {
        InventorySO bag = ScriptableObject.CreateInstance<InventorySO>();
        Set(bag, "<Size>k__BackingField", size);
        bag.Initialize();
        return bag;
    }

    public static ShopInventorySO Shop(params ItemSO[] items)
    {
        ShopInventorySO shop = ScriptableObject.CreateInstance<ShopInventorySO>();
        foreach (ItemSO item in items)
        {
            shop.items.Add(new ShopItem { item = item });
        }
        return shop;
    }

    public static void Set(Object target, string property, int value)
    {
        SerializedObject serialized = new SerializedObject(target);
        serialized.FindProperty(property).intValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void SetPrivate(object target, string member, object value)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        PropertyInfo property = target.GetType().GetProperty(member, flags);
        if (property != null)
        {
            property.SetValue(target, value);
            return;
        }

        target.GetType().GetField(member, flags).SetValue(target, value);
    }
}
