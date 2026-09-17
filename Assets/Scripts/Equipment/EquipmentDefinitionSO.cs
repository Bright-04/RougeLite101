using UnityEngine;

public abstract class EquipmentDefinitionSO : ItemSO, IDestroyableItem, IItemAction
{
    [Header("Identity")]
    [SerializeField] private string equipmentClass;

    /// <summary>
    /// Stable authored equipment identity used by registries, save/load, and other serialized lookups.
    /// Keep this string-based and do not treat ItemSO.ID as a substitute.
    /// </summary>
    public string EquipmentId => ItemId;
    public string EquipmentClass => equipmentClass;

    public virtual string ActionName => "Equip";

    public virtual bool PerformAction(GameObject character)
    {
        return false;
    }
}
