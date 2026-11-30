using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>An item for sale and how many of it are left.</summary>
[Serializable]
public class ShopItem
{
    public ItemSO item;
    [FormerlySerializedAs("maxStock")]
    [Min(0)] public int stock = 1;
}
