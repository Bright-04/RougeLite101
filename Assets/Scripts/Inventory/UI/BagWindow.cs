using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// The bag and what the player wears. At home it shows both the store at home and the bag for the next run.
/// </summary>
public class BagWindow : MonoBehaviour
{
    private enum Gear
    {
        MainWeapon,
        SubWeapon,
        Helmet,
        Chestplate,
        Leggings,
        Boots
    }

    [SerializeField] private UiWindow window;
    [SerializeField] private ItemSlotUI slotPrefab;
    [SerializeField] private Transform grid;
    [Tooltip("Main weapon, second weapon, helmet, chestplate, leggings, boots.")]
    [SerializeField] private ItemSlotUI[] gearSlots;

    [Header("At home")]
    [SerializeField] private GameObject tabs;
    [SerializeField] private Button homeTab;
    [SerializeField] private Button dungeonTab;

    [Header("Selected item")]
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button useButton;
    [SerializeField] private TMP_Text useText;
    [SerializeField] private Button moveOneButton;
    [SerializeField] private TMP_Text moveOneText;
    [SerializeField] private Button moveAllButton;
    [SerializeField] private Button dropButton;

    [Tooltip("Follows the mouse while an item is dragged.")]
    [SerializeField] private Image dragIcon;

    private readonly List<ItemSlotUI> bagSlots = new List<ItemSlotUI>();

    private PlayerControls controls;
    private InventoryController inventory;
    private EquipmentManager equipment;
    private ArmorController armor;
    private InventorySO bag;
    private ItemSlotUI selected;

    private bool IsAtHome => inventory.CurrentInventoryData == inventory.SafeInventory;

    private void Start()
    {
        controls = InputManager.Instance.Controls;
        controls.NavigateUI.OpenInventory.performed += OnOpenPressed;
        controls.UI.CloseInventory.performed += OnClosePressed;

        homeTab.onClick.AddListener(() => ShowBag(inventory.SafeInventory));
        dungeonTab.onClick.AddListener(() => ShowBag(inventory.DungeonInventory));
        useButton.onClick.AddListener(() => UseOrTakeOff(selected));
        moveOneButton.onClick.AddListener(() => MoveSelected(1));
        moveAllButton.onClick.AddListener(() => MoveSelected(int.MaxValue));
        dropButton.onClick.AddListener(DropSelected);

        foreach (ItemSlotUI slot in gearSlots)
        {
            slot.Clicked += Select;
            slot.RightClicked += UseOrTakeOff;
            slot.Submitted += GoToActions;
        }

        window.Closed += HideDragIcon;
        HideDragIcon();
    }

    private void OnDestroy()
    {
        if (controls != null)
        {
            controls.NavigateUI.OpenInventory.performed -= OnOpenPressed;
            controls.UI.CloseInventory.performed -= OnClosePressed;
        }
    }

    private void OnOpenPressed(InputAction.CallbackContext context)
    {
        inventory = FindAnyObjectByType<InventoryController>();
        if (inventory == null || inventory.CurrentInventoryData == null)
        {
            return;
        }

        equipment = inventory.GetComponent<EquipmentManager>();
        armor = inventory.GetComponent<ArmorController>();
        tabs.SetActive(IsAtHome);
        window.Open();
        ShowBag(inventory.CurrentInventoryData);
    }

    private void OnClosePressed(InputAction.CallbackContext context)
    {
        window.Close();
    }

    private void ShowBag(InventorySO shownBag)
    {
        bag = shownBag;
        homeTab.interactable = bag != inventory.SafeInventory;
        dungeonTab.interactable = bag != inventory.DungeonInventory;

        while (bagSlots.Count < bag.Size)
        {
            ItemSlotUI slot = Instantiate(slotPrefab, grid);
            slot.Clicked += Select;
            slot.RightClicked += UseOrTakeOff;
            slot.Submitted += GoToActions;
            slot.Dragged += MoveDragIcon;
            slot.DragEnded += EndDrag;
            slot.Dropped += Swap;
            bagSlots.Add(slot);
        }

        Select(null);
        Refresh();
    }

    // The game stands still while the window is open, so only the player's own actions change anything.
    private void Refresh()
    {
        for (int i = 0; i < bagSlots.Count; i++)
        {
            bool isPartOfBag = i < bag.Size;
            bagSlots[i].gameObject.SetActive(isPartOfBag);
            if (isPartOfBag)
            {
                InventoryItem entry = bag.GetItemAt(i);
                bagSlots[i].Show(entry.item, entry.quantity > 1 ? entry.quantity.ToString() : "");
            }
        }

        for (int i = 0; i < gearSlots.Length; i++)
        {
            gearSlots[i].Show(GetWorn((Gear)i));
        }

        Select(selected);
    }

    private void Select(ItemSlotUI slot)
    {
        if (selected != null)
        {
            selected.SetSelected(false);
        }

        selected = slot != null && slot.Item != null ? slot : null;
        if (selected != null)
        {
            selected.SetSelected(true);
        }

        ShowDetails();
    }

    private void GoToActions(ItemSlotUI slot)
    {
        GamepadFocus.GoToAction(slot.gameObject, useButton, moveOneButton, dropButton);
    }

    private void ShowDetails()
    {
        ItemSO item = selected != null ? selected.Item : null;
        bool isWorn = item != null && IsGear(selected);
        bool canMove = item != null && !isWorn && IsAtHome;

        icon.enabled = item != null;
        icon.sprite = item != null ? item.ItemImage : null;
        nameText.text = item != null ? item.Name : "";
        descriptionText.text = item != null ? item.DescribeWithModifiers() : "Choose an item.";

        useButton.gameObject.SetActive(isWorn || item is IItemAction);
        useText.text = isWorn ? "Take off" : item is IItemAction action ? action.ActionName : "";
        dropButton.gameObject.SetActive(item is IDestroyableItem && !isWorn);

        moveOneButton.gameObject.SetActive(canMove);
        moveOneText.text = bag == inventory.SafeInventory ? "Take along" : "Leave here";
        moveAllButton.gameObject.SetActive(canMove && bag.GetItemAt(bagSlots.IndexOf(selected)).quantity > 1);
    }

    private void UseOrTakeOff(ItemSlotUI slot)
    {
        if (slot == null || slot.Item == null)
        {
            return;
        }

        bool isDone = IsGear(slot) ? TakeOff((Gear)IndexOfGear(slot)) : inventory.Use(bag, bagSlots.IndexOf(slot));
        Refresh();
        if (!isDone)
        {
            Select(slot);
            descriptionText.text = "There is no room in the bag.";
        }
    }

    private void MoveSelected(int amount)
    {
        InventorySO other = bag == inventory.SafeInventory ? inventory.DungeonInventory : inventory.SafeInventory;
        bool isDone = bag.TransferItemTo(other, bagSlots.IndexOf(selected), amount);
        Refresh();
        if (!isDone)
        {
            descriptionText.text = "There is no room in the other bag.";
        }
    }

    private void DropSelected()
    {
        inventory.Drop(bag, bagSlots.IndexOf(selected));
        Refresh();
    }

    private void Swap(ItemSlotUI from, ItemSlotUI to)
    {
        int fromIndex = bagSlots.IndexOf(from);
        int toIndex = bagSlots.IndexOf(to);
        if (fromIndex < 0 || toIndex < 0)
        {
            return;
        }

        bag.SwapItems(fromIndex, toIndex);
        Refresh();
        Select(to);
    }

    private void MoveDragIcon(ItemSlotUI slot, Vector2 position)
    {
        dragIcon.gameObject.SetActive(true);
        dragIcon.sprite = slot.Item.ItemImage;
        dragIcon.transform.position = position;
    }

    private void EndDrag(ItemSlotUI slot)
    {
        HideDragIcon();
    }

    private void HideDragIcon()
    {
        dragIcon.gameObject.SetActive(false);
    }

    private bool IsGear(ItemSlotUI slot)
    {
        return IndexOfGear(slot) >= 0;
    }

    private int IndexOfGear(ItemSlotUI slot)
    {
        return System.Array.IndexOf(gearSlots, slot);
    }

    private ItemSO GetWorn(Gear gear)
    {
        switch (gear)
        {
            case Gear.MainWeapon: return equipment.GetWeaponDefinition(EquipmentManager.WeaponSlot.Main);
            case Gear.SubWeapon: return equipment.GetWeaponDefinition(EquipmentManager.WeaponSlot.Sub);
            case Gear.Helmet: return armor.Get(ArmorType.Helmet);
            case Gear.Chestplate: return armor.Get(ArmorType.Chestplate);
            case Gear.Leggings: return armor.Get(ArmorType.Leggings);
            default: return armor.Get(ArmorType.Boots);
        }
    }

    private bool TakeOff(Gear gear)
    {
        switch (gear)
        {
            case Gear.MainWeapon: return equipment.UnequipWeapon(EquipmentManager.WeaponSlot.Main);
            case Gear.SubWeapon: return equipment.UnequipWeapon(EquipmentManager.WeaponSlot.Sub);
            case Gear.Helmet: return armor.Unequip(ArmorType.Helmet);
            case Gear.Chestplate: return armor.Unequip(ArmorType.Chestplate);
            case Gear.Leggings: return armor.Unequip(ArmorType.Leggings);
            default: return armor.Unequip(ArmorType.Boots);
        }
    }
}
