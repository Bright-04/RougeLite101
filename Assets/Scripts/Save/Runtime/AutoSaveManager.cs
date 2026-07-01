using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoSaveManager : MonoBehaviour
{
    [Header("Auto Save Settings")]
    [SerializeField] private float autoSaveInterval = 60f;
    [SerializeField] private bool enableAutoSave = true;

    [Header("References")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerMoney playerMoney;
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private ArmorController armorController;

    private float autoSaveTimer = 0f;
    private bool isLoaded;

    private void Start()
    {
        // Tìm PlayerStats nếu chưa được gán
        if (playerStats == null)
        {
            playerStats = FindAnyObjectByType<PlayerStats>();
            if (playerStats == null)
            {
                Debug.LogError("AutoSaveManager: PlayerStats not found! Please assign it in the inspector.");
            }
        }

        if (playerMoney == null)
        {
            playerMoney = FindAnyObjectByType<PlayerMoney>();
            if (playerMoney == null)
            {
                Debug.LogError("AutoSaveManager: PlayerMoney not found! Please assign it in the inspector.");
            }
        }

        if (inventoryController == null)
        {
            inventoryController = FindAnyObjectByType<InventoryController>();
            if (inventoryController == null)
            {
                Debug.LogWarning("AutoSaveManager: InventoryController not found. It is needed to save the game.");
            }
        }

        if (equipmentManager == null)
        {
            equipmentManager = FindAnyObjectByType<EquipmentManager>();
            if (equipmentManager == null)
            {
                Debug.LogWarning("AutoSaveManager: EquipmentManager not found. It is needed to save the game.");
            }
        }

        if (armorController == null)
        {
            armorController = FindAnyObjectByType<ArmorController>();
            if (armorController == null)
            {
                Debug.LogWarning("AutoSaveManager: ArmorController not found. It is needed to save the game.");
            }
        }
        LoadGame();
    }

    private void Update()
    {
        if (enableAutoSave)
        {
            autoSaveTimer += Time.deltaTime;

            if (autoSaveTimer >= autoSaveInterval)
            {
                SaveGame();
                autoSaveTimer = 0f;
            }
        }
    }

    private void OnApplicationQuit()
    {
        Debug.Log("Game đang tắt... Đang save...");
        SaveGame();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            Debug.Log("Game bị pause... Đang save...");
            SaveGame();
        }
    }

    public void SaveGame()
    {
        // Saving before the save has been loaded would overwrite it with default values.
        if (!isLoaded)
        {
            return;
        }

        GameSaveData save = SaveSystem.Current;
        save.hasPlayer = true;
        save.stats = new PlayerStatsData(playerStats);
        save.money = new PlayerMoneySaveData(playerMoney);
        save.safeInventory = new SafeInventorySaveData(inventoryController.SafeInventory);
        save.dungeonInventory = new DungeonInventorySaveData(inventoryController.DungeonInventory);
        save.equipment = new EquipmentSaveData(equipmentManager, armorController);

        if (SceneManager.GetActiveScene().name == "GameHome")
        {
            save.hasHubPosition = true;
            save.hubPosition = new GameHomePositionData(playerStats.gameObject);
        }

        SaveSystem.Write();
    }

    private void LoadGame()
    {
        if (playerStats == null || playerMoney == null || inventoryController == null ||
            equipmentManager == null || armorController == null)
        {
            Debug.LogError("AutoSaveManager: Part of the player is missing, so progress will not be loaded or saved.", this);
            return;
        }

        GameSaveData save = SaveSystem.Current;
        if (save.hasPlayer)
        {
            LoadPlayer(save);
        }
        else
        {
            StartNewGame();
        }

        isLoaded = true;
    }

    private void StartNewGame()
    {
        inventoryController.ResetForNewGame();
        playerMoney.ResetForNewGame();
        equipmentManager.EquipStartingWeapons();
        playerStats.RestoreForHub();
    }

    private void LoadPlayer(GameSaveData save)
    {
        playerStats.LoadFromData(save.stats);
        armorController.LoadArmour(save.equipment);
        equipmentManager.LoadWeapons(save.equipment);
        playerStats.RefreshAfterEquipmentLoad();

        playerMoney.LoadFromData(save.money);
        inventoryController.LoadSafeInventory(save.safeInventory);
        inventoryController.LoadDungeonInventory(save.dungeonInventory);

        if (save.hasHubPosition && SceneManager.GetActiveScene().name == "GameHome")
        {
            float[] position = save.hubPosition.position;
            playerStats.transform.position = new Vector3(position[0], position[1], position[2]);
        }
    }

    public void ManualSave()
    {
        SaveGame();
        autoSaveTimer = 0f;
    }

    public static void TrySaveActiveSceneState()
    {
        AutoSaveManager saveManager = FindAnyObjectByType<AutoSaveManager>();
        if (saveManager != null)
        {
            saveManager.ManualSave();
        }
    }
}
