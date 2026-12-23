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
    public static PurchaseResult TryBuy(ShopStock shop, int index, int amount, PlayerMoney money, InventorySO bag)
    {
        if (amount <= 0 || index < 0 || index >= shop.Goods.Count)
        {
            return PurchaseResult.Invalid;
        }

        ShopItem good = shop.Goods[index];
        ItemSO item = good.item;

        if (good.stock < amount) return PurchaseResult.OutOfStock;
        if (!bag.CanFit(item, amount)) return PurchaseResult.NoRoom;
        if (!money.SpendGold(item.BuyPrice * amount)) return PurchaseResult.NotEnoughGold;

        bag.AddItem(item, amount);
        good.stock -= amount;
        return PurchaseResult.Success;
    }

    public static bool TrySell(InventorySO bag, int slotIndex, int amount, PlayerMoney money)
    {
        InventoryItem entry = bag.GetItemAt(slotIndex);
        if (amount <= 0 || entry.IsEmpty)
        {
            return false;
        }

        int soldAmount = System.Math.Min(amount, entry.quantity);
        bag.RemoveItem(slotIndex, soldAmount);
        money.AddGold(entry.item.SellPrice * soldAmount);
        return true;
    }
}
