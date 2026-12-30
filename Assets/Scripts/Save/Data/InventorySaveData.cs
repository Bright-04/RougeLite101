using System;
using System.Collections.Generic;

/// <summary>What lies in the slots of one bag.</summary>
[Serializable]
public class InventorySaveData
{
    public List<InventoryItemSaveData> items = new List<InventoryItemSaveData>();

    public InventorySaveData(InventorySO bag)
    {
        foreach (int index in bag.GetFilledSlots())
        {
            InventoryItem slot = bag.GetItemAt(index);
            items.Add(new InventoryItemSaveData { slotIndex = index, itemId = slot.item.ItemId, quantity = slot.quantity });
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
