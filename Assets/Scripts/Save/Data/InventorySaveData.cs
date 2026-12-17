using System;
using System.Collections.Generic;

/// <summary>What lies in the slots of one bag.</summary>
[Serializable]
public class InventorySaveData
{
    public List<InventoryItemSaveData> items = new List<InventoryItemSaveData>();

    public InventorySaveData(InventorySO bag)
    {
        foreach (KeyValuePair<int, InventoryItem> slot in bag.GetCurrentInventoryState())
        {
            items.Add(new InventoryItemSaveData
            {
                slotIndex = slot.Key,
                itemId = slot.Value.item.ItemId,
                quantity = slot.Value.quantity
            });
        }
    }
}

[Serializable]
public class InventoryItemSaveData
{
    public int slotIndex;
    public string itemId;
    public int quantity;
}
