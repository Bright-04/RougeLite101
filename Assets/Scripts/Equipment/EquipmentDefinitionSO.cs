using UnityEngine;

public abstract class EquipmentDefinitionSO : ItemSO, IDestroyableItem, IItemAction
{
    [SerializeField] private string equipmentClass;

    public string EquipmentClass => equipmentClass;

    public virtual string ActionName => "Equip";

    public virtual bool PerformAction(GameObject character)
    {
        return false;
    }
}
