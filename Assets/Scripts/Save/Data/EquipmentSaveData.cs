using System;

/// <summary>The ids of the weapons and armor the player wears. An empty slot has an empty id.</summary>
[Serializable]
public class EquipmentSaveData
{
    public string mainWeaponId;
    public string subWeaponId;
    public int activeSlot;

    public string helmetArmorId;
    public string chestplateArmorId;
    public string leggingsArmorId;
    public string bootsArmorId;

    public EquipmentSaveData(EquipmentManager equipment, ArmorController armor)
    {
        mainWeaponId = IdOf(equipment.GetWeaponDefinition(EquipmentManager.WeaponSlot.Main));
        subWeaponId = IdOf(equipment.GetWeaponDefinition(EquipmentManager.WeaponSlot.Sub));
        activeSlot = (int)equipment.GetActiveSlot();

        helmetArmorId = IdOf(armor.Get(ArmorType.Helmet));
        chestplateArmorId = IdOf(armor.Get(ArmorType.Chestplate));
        leggingsArmorId = IdOf(armor.Get(ArmorType.Leggings));
        bootsArmorId = IdOf(armor.Get(ArmorType.Boots));
    }

    private static string IdOf(ItemSO item)
    {
        return item != null ? item.ItemId : string.Empty;
    }
}
