using UnityEngine;

/// <summary>Shows both weapons and which one is in use.</summary>
public class WeaponHUDUI : MonoBehaviour
{
    [SerializeField] private WeaponSlotUI mainSlot;
    [SerializeField] private WeaponSlotUI subSlot;

    private EquipmentManager equipment;

    private void Awake()
    {
        mainSlot.OnRightClick += UnequipMain;
        subSlot.OnRightClick += UnequipSub;
    }

    private void Start()
    {
        equipment = FindAnyObjectByType<EquipmentManager>();
        if (equipment == null)
        {
            Debug.LogError("WeaponHUDUI: There is no EquipmentManager in the scene.", this);
            return;
        }

        equipment.OnWeaponChanged += HandleWeaponChanged;
        equipment.OnActiveSlotChanged += HandleActiveSlotChanged;
        Refresh();
    }

    private void OnDestroy()
    {
        if (equipment != null)
        {
            equipment.OnWeaponChanged -= HandleWeaponChanged;
            equipment.OnActiveSlotChanged -= HandleActiveSlotChanged;
        }
    }

    private void HandleWeaponChanged(EquipmentManager.WeaponSlot slot, WeaponDefinitionSO weapon)
    {
        Refresh();
    }

    private void HandleActiveSlotChanged(EquipmentManager.WeaponSlot slot)
    {
        Refresh();
    }

    private void UnequipMain()
    {
        equipment.UnequipWeapon(EquipmentManager.WeaponSlot.Main);
    }

    private void UnequipSub()
    {
        equipment.UnequipWeapon(EquipmentManager.WeaponSlot.Sub);
    }

    private void Refresh()
    {
        Show(mainSlot, EquipmentManager.WeaponSlot.Main);
        Show(subSlot, EquipmentManager.WeaponSlot.Sub);
    }

    private void Show(WeaponSlotUI view, EquipmentManager.WeaponSlot slot)
    {
        view.Show(equipment.GetWeaponDefinition(slot), equipment.GetActiveSlot() == slot);
    }
}
