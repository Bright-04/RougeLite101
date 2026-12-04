using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewConsumableItem", menuName = "Inventory/ConsumableItemSO")]
public class ConsumableItemSO : ItemSO, IDestroyableItem, IItemAction
{
    public string ActionName => "Use";

    public bool PerformAction(GameObject character)
    {
        PlayerStatModifierSO.ApplyAll(modifiersData, character);
        return true;
    }
}