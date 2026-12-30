using System.Collections.Generic;
using System.Linq;

/// <summary>What a shop has for sale until the next run is over.</summary>
public sealed class ShopStock
{
    private readonly List<ShopItem> goods;

    public ShopStock(IEnumerable<ShopItem> goods)
    {
        this.goods = goods.ToList();
    }

    public IReadOnlyList<ShopItem> Goods => goods;

    public ShopSaveData ToSaveData(string shopId)
    {
        return new ShopSaveData
        {
            shopId = shopId,
            items = goods.Select(good => new ShopItemSaveData { itemId = good.item.ItemId, currentStock = good.stock }).ToList()
        };
    }
}
