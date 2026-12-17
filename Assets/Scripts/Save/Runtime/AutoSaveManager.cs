using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Loads the player when the game starts, and saves every minute, on quitting and on request.</summary>
public class AutoSaveManager : MonoBehaviour
{
    private const string HubScene = "GameHome";

    [SerializeField] private float autoSaveInterval = 60f;

    private PlayerStats stats;
    private PlayerMoney money;
    private InventoryController inventory;
    private EquipmentManager equipment;
    private ArmorController armor;

    private float secondsSinceSave;
    private bool isLoaded;

    private static bool IsInHub => SceneManager.GetActiveScene().name == HubScene;

    private void Start()
    {
        stats = FindAnyObjectByType<PlayerStats>();
        money = stats.GetComponentInChildren<PlayerMoney>(true);
        inventory = stats.GetComponentInChildren<InventoryController>(true);
        equipment = stats.GetComponentInChildren<EquipmentManager>(true);
        armor = stats.GetComponentInChildren<ArmorController>(true);

        if (SaveSystem.Current.hasPlayer)
        {
            Load(SaveSystem.Current);
        }
        else
        {
            StartNewGame();
        }

        isLoaded = true;
    }

    private void Update()
    {
        secondsSinceSave += Time.deltaTime;
        if (secondsSinceSave >= autoSaveInterval)
        {
            Save();
        }
    }

    private void OnApplicationQuit()
    {
        Save();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            Save();
        }
    }

    /// <summary>Saves the running game. Does nothing in the main menu, where there is no player.</summary>
    public static void SaveNow()
    {
        AutoSaveManager manager = FindAnyObjectByType<AutoSaveManager>();
        if (manager != null)
        {
            manager.Save();
        }
    }

    private void Save()
    {
        // Saving before the save has been loaded would overwrite it with default values.
        if (!isLoaded)
        {
            return;
        }

        secondsSinceSave = 0f;

        GameSaveData save = SaveSystem.Current;
        save.hasPlayer = true;
        save.stats = new PlayerStatsData(stats);
        save.money = new PlayerMoneySaveData(money);
        save.safeInventory = new InventorySaveData(inventory.SafeInventory);
        save.dungeonInventory = new InventorySaveData(inventory.DungeonInventory);
        save.equipment = new EquipmentSaveData(equipment, armor);

        if (IsInHub)
        {
            save.hasHubPosition = true;
            save.hubPosition = new GameHomePositionData(stats.transform.position);
        }

        SaveSystem.Write();
    }

    private void StartNewGame()
    {
        inventory.ResetForNewGame();
        money.ResetForNewGame();
        equipment.EquipStartingWeapons();
        stats.RestoreForHub();
    }

    private void Load(GameSaveData save)
    {
        stats.LoadFromData(save.stats);
        armor.LoadArmour(save.equipment);
        equipment.LoadWeapons(save.equipment);
        stats.RefillHealthAndMana();

        money.LoadFromData(save.money);
        inventory.Load(save.safeInventory, save.dungeonInventory);

        if (save.hasHubPosition && IsInHub)
        {
            stats.transform.position = save.hubPosition.ToVector();
        }
    }
}
