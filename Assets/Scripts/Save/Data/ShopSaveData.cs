using System;
using System.Collections.Generic;

[Serializable]
public class ShopSaveData
{
    public string shopId;
    public List<ShopItemSaveData> items = new List<ShopItemSaveData>();
}

[Serializable]
public class ShopItemSaveData
{
    public string itemId;
    public int currentStock;
}
