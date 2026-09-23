using UnityEngine;

public class ArmourUI : MonoBehaviour
{
    [SerializeField] private ArmorController armorController;

    [Header("Icon Displays")]
    [SerializeField] private ArmourSlotUI helmetIcon;
    [SerializeField] private ArmourSlotUI chestplateIcon;
    [SerializeField] private ArmourSlotUI leggingIcon;
    [SerializeField] private ArmourSlotUI bootsIcon;

    private void Start()
    {
        if (armorController == null)
        {
            armorController = FindFirstObjectByType<ArmorController>(FindObjectsInactive.Include);
        }
        if (armorController == null)
        {
            Debug.LogError("ArmourController not found.");
            return;
        }
        armorController.OnArmourChanged += RefreshUI;
        RefreshUI();

        helmetIcon.OnRightMouseBtnClickArmourSlot += HandleRightClick;
        chestplateIcon.OnRightMouseBtnClickArmourSlot += HandleRightClick;
        leggingIcon.OnRightMouseBtnClickArmourSlot += HandleRightClick;
        bootsIcon.OnRightMouseBtnClickArmourSlot += HandleRightClick;
    }

    private void OnDestroy()
    {
        if (armorController != null)
        {
            armorController.OnArmourChanged -= RefreshUI;
        }
        helmetIcon.OnRightMouseBtnClickArmourSlot -= HandleRightClick;
        chestplateIcon.OnRightMouseBtnClickArmourSlot -= HandleRightClick;
        leggingIcon.OnRightMouseBtnClickArmourSlot -= HandleRightClick;
        bootsIcon.OnRightMouseBtnClickArmourSlot -= HandleRightClick;
    }

    private void RefreshUI()
    {
        UpdateSlot(helmetIcon, armorController.Helmet);
        UpdateSlot(chestplateIcon, armorController.Chestplate);
        UpdateSlot(leggingIcon, armorController.Leggings);
        UpdateSlot(bootsIcon, armorController.Boots);
    }

    // Empty slots stay hidden, so that they don't draw the eye away from the fight.
    private static void UpdateSlot(ArmourSlotUI slot, ArmorDefinitionSO armour)
    {
        slot.gameObject.SetActive(armour != null);
        if (armour != null)
        {
            slot.ItemImage.sprite = armour.ItemImage;
        }
    }

    private void HandleRightClick(ArmourSlotUI slot)
    {
        if (armorController != null)
        {
            armorController.Unequip(slot.ArmorType);
        }

    }
}
