using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>A bag with a fixed number of slots. What lies in it belongs to the save, not to this asset.</summary>
[CreateAssetMenu(fileName = "NewInventory", menuName = "Inventory/InventorySO")]
public class InventorySO : ScriptableObject
{
    [field: SerializeField]
    public int Size { get; private set; } = 30;

    [NonSerialized] private InventoryItem[] slots;

    private InventoryItem[] Slots => slots ??= new InventoryItem[Size];

    public InventoryItem GetItemAt(int index)
    {
        return Slots[index];
    }

    /// <returns>The numbers of the slots that hold something.</returns>
    public List<int> GetFilledSlots()
    {
        return Enumerable.Range(0, Size).Where(index => !Slots[index].IsEmpty).ToList();
    }

    /// <summary>True when the whole quantity would fit, counting free slots and room left in stacks.</summary>
    public bool CanFit(ItemSO item, int quantity)
    {
        return Enumerable.Range(0, Size).Sum(index => RoomFor(item, index)) >= quantity;
    }

    /// <summary>Fills up stacks of the item first, then free slots.</summary>
    /// <returns>The quantity that did not fit.</returns>
    public int AddItem(ItemSO item, int quantity)
    {
        IEnumerable<int> stacksFirst = Enumerable.Range(0, Size).OrderBy(index => Slots[index].IsEmpty);
        foreach (int index in stacksFirst.ToArray())
        {
            int added = Mathf.Min(quantity, RoomFor(item, index));
            if (added > 0)
            {
                SetItemAt(index, item, Slots[index].quantity + added);
                quantity -= added;
            }
        }

        return quantity;
    }

    /// <summary>Replaces what lies in the slot. A slot that the bag does not have is ignored.</summary>
    public void SetItemAt(int index, ItemSO item, int quantity)
    {
        if (index >= 0 && index < Size)
        {
            Slots[index] = quantity > 0 ? new InventoryItem { item = item, quantity = quantity } : default;
        }
    }

    public void RemoveItem(int index, int quantity)
    {
        SetItemAt(index, Slots[index].item, Slots[index].quantity - quantity);
    }

    public void SwapItems(int first, int second)
    {
        (Slots[first], Slots[second]) = (Slots[second], Slots[first]);
    }

    public void Clear()
    {
        slots = null;
    }

    /// <returns>False if the slot is empty or the other bag has no room for any of it.</returns>
    public bool TransferItemTo(InventorySO target, int index, int quantity)
    {
        InventoryItem entry = Slots[index];
        if (entry.IsEmpty)
        {
            return false;
        }

        int wanted = Mathf.Min(quantity, entry.quantity);
        int moved = wanted - target.AddItem(entry.item, wanted);
        RemoveItem(index, moved);
        return moved > 0;
    }

    /// <summary>What does not fit stays in this bag.</summary>
    public void TransferAllTo(InventorySO target)
    {
        foreach (int index in GetFilledSlots())
        {
            TransferItemTo(target, index, Slots[index].quantity);
        }
    }

    private int RoomFor(ItemSO item, int index)
    {
        InventoryItem slot = Slots[index];
        int capacity = item.IsStackable ? item.MaxStackSize : 1;
        return slot.IsEmpty || slot.item == item ? Mathf.Max(0, capacity - slot.quantity) : 0;
    }
}

/// <summary>What lies in one slot of a bag.</summary>
[Serializable]
public struct InventoryItem
{
    public int quantity;
    public ItemSO item;

    public bool IsEmpty => item == null;
}
