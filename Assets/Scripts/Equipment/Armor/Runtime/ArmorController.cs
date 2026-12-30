using System;
using UnityEngine;

/// <summary>The four pieces of armor the player wears, and the bonuses they give.</summary>
public class ArmorController : MonoBehaviour
{
    [SerializeField] private ItemDatabase itemDatabase;

    private readonly ArmorDefinitionSO[] worn = new ArmorDefinitionSO[Enum.GetValues(typeof(ArmorType)).Length];

    private InventoryController inventoryController;

    private void Awake()
    {
        inventoryController = GetComponent<InventoryController>();
    }

    /// <returns>The piece that is worn there, or null.</returns>
    public ArmorDefinitionSO Get(ArmorType type)
    {
        return worn[(int)type];
    }

    /// <summary>Puts the armor on. A piece that is replaced goes into the bag.</summary>
    /// <returns>False when the piece being replaced has no room in the bag. Nothing changes then.</returns>
    public bool Equip(ArmorDefinitionSO armor)
    {
        ArmorDefinitionSO replaced = Get(armor.ArmorType);
        if (replaced != null && !TryReturnToBag(replaced))
        {
            return false;
        }

        PutOn(armor);
        return true;
    }

    /// <returns>False when the slot is empty or the bag has no room. The armor stays on then.</returns>
    public bool Unequip(ArmorType type)
    {
        ArmorDefinitionSO removed = Get(type);
        if (removed == null || !TryReturnToBag(removed))
        {
            return false;
        }

        TakeOff(type);
        return true;
    }

    public void Load(EquipmentSaveData save)
    {
        foreach (ArmorType type in Enum.GetValues(typeof(ArmorType)))
        {
            TakeOff(type);
        }

        foreach (string id in new[] { save.helmetArmorId, save.chestplateArmorId, save.leggingsArmorId, save.bootsArmorId })
        {
            if (itemDatabase.GetItem(id) is ArmorDefinitionSO armor)
            {
                PutOn(armor);
            }
        }
    }

    /// <summary>Adds the bonuses of all worn armor again after all bonuses were cleared.</summary>
    public void ReapplyArmorBuffs()
    {
        foreach (ArmorDefinitionSO armor in worn)
        {
            if (armor != null)
            {
                PlayerStatModifierSO.ApplyAll(armor.modifiersData, gameObject);
            }
        }
    }

    private bool TryReturnToBag(ArmorDefinitionSO armor)
    {
        InventorySO bag = inventoryController.CurrentInventoryData;
        return bag != null && bag.AddItem(armor, 1) == 0;
    }

    private void PutOn(ArmorDefinitionSO armor)
    {
        TakeOff(armor.ArmorType);
        worn[(int)armor.ArmorType] = armor;
        PlayerStatModifierSO.ApplyAll(armor.modifiersData, gameObject);
    }

    private void TakeOff(ArmorType type)
    {
        ArmorDefinitionSO armor = Get(type);
        if (armor != null)
        {
            PlayerStatModifierSO.RemoveAll(armor.modifiersData, gameObject);
            worn[(int)type] = null;
        }
    }
}
