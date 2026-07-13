using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>The player's stats, health, mana and death.</summary>
public class PlayerStats : MonoBehaviour
{
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private ArmorController armorController;
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private string fallbackHubSceneName = "GameHome";

    [SerializeField] private StatSheet sheet = new StatSheet();
    [Tooltip("Seconds without damage after each hit.")]
    [SerializeField] private float damageCooldown = 0.75f;

    private float damageTimer;
    private bool hasLoadedSave;

    public StatSheet Sheet => sheet;
    public float CurrentHealth { get; private set; }
    public float CurrentMana { get; private set; }
    public bool IsDead { get; private set; }

    public float MaxHealth => sheet.Get(StatType.MaxHealth);
    public float MaxMana => sheet.Get(StatType.MaxMana);

    // In Awake, because the save manager needs these in its Start.
    private void Awake()
    {
        if (equipmentManager == null)
        {
            equipmentManager = GetComponent<EquipmentManager>();
        }

        if (armorController == null)
        {
            armorController = GetComponent<ArmorController>();
        }

        if (inventoryController == null)
        {
            inventoryController = GetComponent<InventoryController>();
        }
    }

    private void Start()
    {
        if (!hasLoadedSave)
        {
            RefillHealthAndMana();
        }
    }

    // Health does not come back by itself, so waiting cannot change the adaptive difficulty.
    private void Update()
    {
        if (IsDead)
        {
            return;
        }

        RestoreMana(sheet.Get(StatType.ManaRegen) * Time.deltaTime);
        damageTimer = Mathf.Max(0f, damageTimer - Time.deltaTime);
    }

    public float Get(StatType stat)
    {
        return sheet.Get(stat);
    }

    /// <summary>Changes a stat until bonuses are rebuilt. Full health and mana stay full when their maximum changes.</summary>
    public void AddBonus(StatType stat, float amount)
    {
        bool hadFullHealth = CurrentHealth >= MaxHealth;
        bool hadFullMana = CurrentMana >= MaxMana;

        sheet.AddBonus(stat, amount);

        CurrentHealth = hadFullHealth ? MaxHealth : Mathf.Min(CurrentHealth, MaxHealth);
        CurrentMana = hadFullMana ? MaxMana : Mathf.Min(CurrentMana, MaxMana);
    }

    public void GainExperience(float amount)
    {
        sheet.GainExperience(amount);
    }

    public void RestoreHealth(float amount)
    {
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
    }

    public void RestoreMana(float amount)
    {
        CurrentMana = Mathf.Min(MaxMana, CurrentMana + amount);
    }

    public void UseMana(float amount)
    {
        CurrentMana = Mathf.Max(0f, CurrentMana - amount);
    }

    /// <summary>Blocks all damage for a while. Never shortens protection the player already has.</summary>
    public void TriggerInvincibility(float duration)
    {
        damageTimer = Mathf.Max(damageTimer, duration);
    }

    /// <returns>False if the hit did nothing, because the player is dead or cannot be hurt right now.</returns>
    public bool TakeDamage(float damage)
    {
        if (IsDead || damageTimer > 0f || damage <= 0f)
        {
            return false;
        }

        float reducedDamage = Mathf.Max(1f, damage - sheet.Get(StatType.Defense));
        CurrentHealth = Mathf.Max(0f, CurrentHealth - reducedDamage);
        damageTimer = damageCooldown;
        DdaTelemetryService.Instance?.RecordDamageTaken(reducedDamage);

        if (CurrentHealth <= 0f)
        {
            Die();
        }

        return true;
    }

    /// <summary>
    /// Makes the player ready for a new run. Every way back to the hub must call this.
    /// </summary>
    public void RestoreForHub()
    {
        IsDead = false;
        damageTimer = 0f;
        ResetTransientState();
        RebuildBonuses();
        RefillHealthAndMana();
    }

    public void ResetTransientState()
    {
        if (TryGetComponent(out Flash flash))
        {
            flash.ResetMaterial();
        }

        if (TryGetComponent(out Knockback knockback))
        {
            knockback.ResetState();
        }
    }

    /// <summary>Restores level and experience. Load equipment next, then call RefillHealthAndMana.</summary>
    public void LoadFromData(PlayerStatsData data)
    {
        if (data == null)
        {
            Debug.LogWarning("PlayerStats: LoadFromData called with null data.", this);
            return;
        }

        hasLoadedSave = true;
        IsDead = false;
        sheet.ClearBonuses();
        sheet.SetProgress(Mathf.RoundToInt(data.level), data.currentExp);
        RefillHealthAndMana();
    }

    public void RefillHealthAndMana()
    {
        CurrentHealth = MaxHealth;
        CurrentMana = MaxMana;
    }

    private void RebuildBonuses()
    {
        sheet.ClearBonuses();
        equipmentManager?.ReapplyWeaponBuffs();
        armorController?.ReapplyArmorBuffs();
    }

    private void Die()
    {
        IsDead = true;
        if (inventoryController != null)
        {
            inventoryController.OnPlayerDeath();
        }

        RunResultController runResultController = RunResultController.Instance != null
            ? RunResultController.Instance
            : FindAnyObjectByType<RunResultController>(FindObjectsInactive.Include);

        if (runResultController == null || !runResultController.ShowLose(this))
        {
            Debug.LogError("PlayerStats: The lose screen could not be shown, so the player returns to the hub.", this);
            ReturnToHub();
        }
    }

    private void ReturnToHub()
    {
        AutoSaveManager.TrySaveActiveSceneState();
        RestoreForHub();
        transform.position = new Vector3(0f, 9f, 0f);
        SceneManager.LoadScene(fallbackHubSceneName);
    }
}
