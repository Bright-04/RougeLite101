using UnityEngine;

public enum ArmorType
{
    Helmet,
    Chestplate,
    Leggings,
    Boots
}

/// <summary>A piece of armor.</summary>
[CreateAssetMenu(fileName = "NewArmor", menuName = "Equipment/Armor Definition")]
public class ArmorDefinitionSO : EquipmentDefinitionSO
{
    [Header("Armor")]
    [SerializeField] private ArmorType armorType;

    public ArmorType ArmorType => armorType;

    public override bool PerformAction(GameObject character)
    {
        return character.TryGetComponent(out ArmorController controller) && controller.Equip(this);
    }
}
