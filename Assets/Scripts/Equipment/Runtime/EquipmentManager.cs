using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>The two weapons the player carries: equips, swaps, uses and saves them.</summary>
public class EquipmentManager : MonoBehaviour
{
    public enum WeaponSlot
    {
        Main = 0,
        Sub = 1
    }

    [SerializeField] private WeaponHolder holder;
    [SerializeField] private WeaponRegistry weaponRegistry;
    [SerializeField] private WeaponDefinitionSO startingMainWeapon;
    [SerializeField] private WeaponDefinitionSO startingSubWeapon;

    private readonly Weapon[] weapons = new Weapon[2];

    private WeaponSlot activeSlot = WeaponSlot.Main;
    private InventoryController inventoryController;
    private InputAction attackAction;
    private InputAction swapWeaponAction;
    private bool hasLoadedWeapons;

    public event Action<WeaponSlot, WeaponDefinitionSO> OnWeaponChanged;
    public event Action<WeaponSlot> OnActiveSlotChanged;

    private void Awake()
    {
        weaponRegistry.Initialize();
        inventoryController = GetComponent<InventoryController>();
    }

    private void Start()
    {
        if (InputManager.Instance == null)
        {
            Debug.LogError("InputManager.Instance is null! Make sure InputManager prefab exists in the scene.");
            return;
        }

        PlayerControls controls = InputManager.Instance.Controls;
        attackAction = controls.Combat.Attack;
        swapWeaponAction = controls.Combat.SwapWeapon;
        attackAction.started += OnAttackPerformed;
        swapWeaponAction.performed += OnSwapWeaponPerformed;

        // A loaded player who carries no weapons chose that, so don't hand out new ones.
        if (!hasLoadedWeapons)
        {
            EquipStartingWeapons();
        }

        SetActiveSlot(activeSlot);
    }

    private void OnDestroy()
    {
        if (attackAction != null) attackAction.started -= OnAttackPerformed;
        if (swapWeaponAction != null) swapWeaponAction.performed -= OnSwapWeaponPerformed;
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        Weapon weapon = weapons[(int)activeSlot];
        if (weapon != null)
        {
            weapon.Use();
        }
    }

    private void OnSwapWeaponPerformed(InputAction.CallbackContext context)
    {
        WeaponSlot other = OtherThan(activeSlot);
        if (weapons[(int)other] != null)
        {
            SetActiveSlot(other);
        }
    }

    public WeaponSlot GetActiveSlot()
    {
        return activeSlot;
    }

    public WeaponDefinitionSO GetWeaponDefinition(WeaponSlot slot)
    {
        Weapon weapon = weapons[(int)slot];
        return weapon != null ? weapon.Definition : null;
    }

    public string GetMainWeaponId()
    {
        return IdOf(WeaponSlot.Main);
    }

    public string GetSubWeaponId()
    {
        return IdOf(WeaponSlot.Sub);
    }

    public void EquipStartingWeapons()
    {
        if (weapons[0] != null || weapons[1] != null)
        {
            return;
        }

        if (startingMainWeapon != null) PutIntoSlot(WeaponSlot.Main, startingMainWeapon);
        if (startingSubWeapon != null) PutIntoSlot(WeaponSlot.Sub, startingSubWeapon);
        SetActiveSlot(WeaponSlot.Main);
    }

    /// <summary>
    /// Puts the weapon into an empty slot. If both are taken, it replaces the one in use, which goes into the bag.
    /// </summary>
    /// <returns>False if the bag has no room for the replaced weapon.</returns>
    public bool EquipWeapon(WeaponDefinitionSO definition)
    {
        if (definition == null)
        {
            return false;
        }

        if (weapons[(int)WeaponSlot.Main] == null)
        {
            PutIntoSlot(WeaponSlot.Main, definition);
            SetActiveSlot(WeaponSlot.Main);
            return true;
        }

        if (weapons[(int)WeaponSlot.Sub] == null)
        {
            PutIntoSlot(WeaponSlot.Sub, definition);
            return true;
        }

        if (!TryReturnToBag(GetWeaponDefinition(activeSlot)))
        {
            return false;
        }

        PutIntoSlot(activeSlot, definition);
        SetActiveSlot(activeSlot);
        return true;
    }

    /// <returns>False if the slot is empty or the bag is full.</returns>
    public bool UnequipWeapon(WeaponSlot slot)
    {
        WeaponDefinitionSO definition = GetWeaponDefinition(slot);
        if (definition == null || !TryReturnToBag(definition))
        {
            return false;
        }

        ClearSlot(slot);
        SetActiveSlot(activeSlot);
        return true;
    }

    public void LoadWeapons(EquipmentSaveData data)
    {
        hasLoadedWeapons = true;
        LoadSlot(WeaponSlot.Main, data.mainWeaponId);
        LoadSlot(WeaponSlot.Sub, data.subWeaponId);
        SetActiveSlot((WeaponSlot)data.activeSlot);
    }

    /// <summary>Adds the bonuses of both weapons again after all bonuses were cleared.</summary>
    public void ReapplyWeaponBuffs()
    {
        foreach (Weapon weapon in weapons)
        {
            if (weapon != null)
            {
                PlayerStatModifierSO.ApplyAll(weapon.Definition.modifiersData, gameObject);
            }
        }
    }

    private void LoadSlot(WeaponSlot slot, string weaponId)
    {
        ClearSlot(slot);

        WeaponDefinitionSO definition = weaponRegistry.GetById(weaponId);
        if (definition != null)
        {
            PutIntoSlot(slot, definition);
        }
    }

    private void PutIntoSlot(WeaponSlot slot, WeaponDefinitionSO definition)
    {
        ClearSlot(slot);

        Weapon weapon = Instantiate(definition.WeaponPrefab, holder.transform).GetComponent<Weapon>();
        weapon.name = definition.name;
        weapon.Init(definition, holder);
        weapon.gameObject.SetActive(false);
        weapons[(int)slot] = weapon;

        PlayerStatModifierSO.ApplyAll(definition.modifiersData, gameObject);
        OnWeaponChanged?.Invoke(slot, definition);
    }

    private void ClearSlot(WeaponSlot slot)
    {
        Weapon weapon = weapons[(int)slot];
        if (weapon == null)
        {
            return;
        }

        PlayerStatModifierSO.RemoveAll(weapon.Definition.modifiersData, gameObject);
        weapons[(int)slot] = null;
        holder.Hold(weapons[(int)activeSlot]);
        Destroy(weapon.gameObject);
        OnWeaponChanged?.Invoke(slot, null);
    }

    // An empty slot is only used if the other one is empty too.
    private void SetActiveSlot(WeaponSlot slot)
    {
        if (weapons[(int)slot] == null && weapons[(int)OtherThan(slot)] != null)
        {
            slot = OtherThan(slot);
        }

        activeSlot = slot;
        holder.Hold(weapons[(int)slot]);
        OnActiveSlotChanged?.Invoke(slot);
    }

    private bool TryReturnToBag(WeaponDefinitionSO definition)
    {
        InventorySO bag = inventoryController != null ? inventoryController.CurrentInventoryData : null;
        return bag != null && bag.AddItem(definition, 1) == 0;
    }

    private string IdOf(WeaponSlot slot)
    {
        WeaponDefinitionSO definition = GetWeaponDefinition(slot);
        return definition != null ? definition.WeaponId : string.Empty;
    }

    private static WeaponSlot OtherThan(WeaponSlot slot)
    {
        return slot == WeaponSlot.Main ? WeaponSlot.Sub : WeaponSlot.Main;
    }
}
