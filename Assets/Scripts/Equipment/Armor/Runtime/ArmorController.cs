using System;
using UnityEngine;

public class ArmorController : MonoBehaviour
{
    public ArmorDefinitionSO Helmet { get; private set; }
    public ArmorDefinitionSO Chestplate { get; private set; }
    public ArmorDefinitionSO Leggings { get; private set; }
    public ArmorDefinitionSO Boots { get; private set; }

    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private ArmorRegistry registry;
    public event Action OnArmourChanged;

    private void Start()
    {

        if (inventoryController == null)
        {
            inventoryController = GetComponent<InventoryController>();
        }

        if (inventoryController == null)
        {
            Debug.LogError("InventoryController not found on " + gameObject.name);

        }
    }

    /// <returns>False when the piece being replaced has no room in the bag. Nothing changes then.</returns>
    public bool Equip(ArmorDefinitionSO armour)
    {
        ArmorDefinitionSO replaced = GetArmor(armour.ArmorType);
        if (!TryReturnToBag(replaced))
        {
            return false;
        }

        SetArmor(armour.ArmorType, armour);
        OnArmourChanged?.Invoke();
        return true;
    }

    /// <returns>False when the slot is empty or the bag has no room. The armor stays on then.</returns>
    public bool Unequip(ArmorType type)
    {
        ArmorDefinitionSO removed = GetArmor(type);
        if (removed == null || !TryReturnToBag(removed))
        {
            return false;
        }

        SetArmor(type, null);
        OnArmourChanged?.Invoke();
        return true;
    }

    private bool TryReturnToBag(ArmorDefinitionSO armor)
    {
        if (armor == null)
        {
            return true;
        }

        InventorySO bag = inventoryController != null ? inventoryController.CurrentInventoryData : null;
        if (bag == null || !bag.CanFit(armor, 1))
        {
            return false;
        }

        armor.ResetModifierData(gameObject);
        bag.AddItem(armor, 1);
        return true;
    }

    private ArmorDefinitionSO GetArmor(ArmorType type)
    {
        switch (type)
        {
            case ArmorType.Helmet: return Helmet;
            case ArmorType.Chestplate: return Chestplate;
            case ArmorType.Leggings: return Leggings;
            default: return Boots;
        }
    }

    private void SetArmor(ArmorType type, ArmorDefinitionSO armor)
    {
        switch (type)
        {
            case ArmorType.Helmet: Helmet = armor; break;
            case ArmorType.Chestplate: Chestplate = armor; break;
            case ArmorType.Leggings: Leggings = armor; break;
            case ArmorType.Boots: Boots = armor; break;
        }
    }

    public void LoadArmour(EquipmentSaveData data)
    {
        ClearLoadedArmor();

        ApplyLoadedArmor(registry.GetById(data.helmetArmorId));
        ApplyLoadedArmor(registry.GetById(data.chestplateArmorId));
        ApplyLoadedArmor(registry.GetById(data.leggingsArmorId));
        ApplyLoadedArmor(registry.GetById(data.bootsArmorId));

        OnArmourChanged?.Invoke();
    }

    private void ApplyLoadedArmor(ArmorDefinitionSO armor)
    {
        if (armor == null) return;

        switch (armor.ArmorType)
        {
            case ArmorType.Helmet:
                Helmet = armor;
                break;

            case ArmorType.Chestplate:
                Chestplate = armor;
                break;

            case ArmorType.Leggings:
                Leggings = armor;
                break;

            case ArmorType.Boots:
                Boots = armor;
                break;
        }

        foreach (ModifierData data in armor.modifiersData)
        {
            data.statModifier.AffectCharacter(gameObject, data.value);
        }
    }

    private void ClearLoadedArmor()
    {
        RemoveArmorStats(Helmet);
        RemoveArmorStats(Chestplate);
        RemoveArmorStats(Leggings);
        RemoveArmorStats(Boots);

        Helmet = null;
        Chestplate = null;
        Leggings = null;
        Boots = null;
    }

    private void RemoveArmorStats(ArmorDefinitionSO armor)
    {
        if (armor == null) return;

        foreach (ModifierData data in armor.modifiersData)
        {
            data.statModifier.AffectCharacter(gameObject, -data.value);
        }
    }

    public void ReapplyArmorBuffs()
    {
        ReapplyArmor(Helmet);
        ReapplyArmor(Chestplate);
        ReapplyArmor(Leggings);
        ReapplyArmor(Boots);
    }

    private void ReapplyArmor(ArmorDefinitionSO armor)
    {
        if (armor == null)
            return;

        foreach (ModifierData data in armor.modifiersData)
        {
            data.statModifier.AffectCharacter(gameObject, data.value);
        }
    }
}
