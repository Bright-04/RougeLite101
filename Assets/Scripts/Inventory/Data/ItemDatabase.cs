using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItemDatabase", menuName = "Inventory/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField]
    private List<ItemSO> items;

    private Dictionary<string, ItemSO> lookup;

    public void Initialize()
    {
        lookup = new();

        foreach (var item in items)
        {
            lookup[item.ItemId] = item;
            foreach (string formerId in item.FormerIds)
            {
                lookup[formerId] = item;
            }
        }
    }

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
           
        lookup.TryGetValue(id, out var item);

        return item;
    }
}
