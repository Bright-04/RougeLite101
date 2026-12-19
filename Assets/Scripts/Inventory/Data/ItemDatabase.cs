using System.Collections.Generic;
using UnityEngine;

/// <summary>Every item of the game. Saves store ids, and this finds the item that belongs to one.</summary>
[CreateAssetMenu(fileName = "NewItemDatabase", menuName = "Inventory/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private List<ItemSO> items;

    private Dictionary<string, ItemSO> lookup;

    public void Initialize()
    {
        lookup = new Dictionary<string, ItemSO>();
        foreach (ItemSO item in items)
        {
            lookup[item.ItemId] = item;
            foreach (string formerId in item.FormerIds)
            {
                lookup[formerId] = item;
            }
        }
    }

    /// <returns>Null for an empty id and for an item that no longer exists.</returns>
    public ItemSO GetItem(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        if (lookup == null)
        {
            Initialize();
        }

        if (!lookup.TryGetValue(id, out ItemSO item))
        {
            Debug.LogWarning($"ItemDatabase: The item '{id}' does not exist any more.", this);
        }

        return item;
    }
}
