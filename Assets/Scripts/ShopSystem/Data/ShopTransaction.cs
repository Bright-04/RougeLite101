using System.Collections.Generic;

public enum PurchaseResult
{
    Success,
    Invalid,
    OutOfStock,
    NotEnoughGold,
    NoRoom
}

/// <summary>
/// Buying and selling rules, without any UI. A refused trade changes nothing.
/// </summary>
public static class ShopTransaction
{
    public static PurchaseResult TryBuy(ShopInventorySO shop, int index, int amount, PlayerMoney money, InventorySO bag)
    {
        if (amount <= 0 || index < 0 || index >= shop.items.Count || shop.GetItemAt(index).IsEmpty)
        {
            return PurchaseResult.Invalid;
        }

        ItemSO item = shop.GetItemAt(index).item;

        if (!shop.CanBuy(index, amount)) return PurchaseResult.OutOfStock;
        if (!bag.CanFit(item, amount)) return PurchaseResult.NoRoom;
        if (!money.SpendGold(item.BuyPrice * amount)) return PurchaseResult.NotEnoughGold;

        bag.AddItem(item, amount);
        shop.RemoveStock(index, amount);
        return PurchaseResult.Success;
    }

    /// <param name="listIndex">Position among the filled slots, which is what the shop shows.</param>
    public static bool TrySell(InventorySO bag, int listIndex, int amount, PlayerMoney money)
    {
        List<(int slotIndex, InventoryItem item)> filledSlots = bag.GetNonEmptyItemsWithIndex();
        if (amount <= 0 || listIndex < 0 || listIndex >= filledSlots.Count)
        {
            return false;
        }

        (int slotIndex, InventoryItem entry) = filledSlots[listIndex];
        int soldAmount = System.Math.Min(amount, entry.quantity);

        bag.RemoveItem(slotIndex, soldAmount);
        money.AddGold(entry.item.SellPrice * soldAmount);
        return true;
    }
}
