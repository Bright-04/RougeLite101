using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The player's two bags: the store at home and the one for a run, which is lost on death.
/// </summary>
public class InventoryController : MonoBehaviour
{
    private const string DungeonScene = "Dungeon";

    [SerializeField] private InventorySO safeInventoryData;
    [SerializeField] private InventorySO dungeonInventoryData;
    [SerializeField] private GameObject pickupableItemPrefab;
    [SerializeField] private ItemDatabase itemDatabase;
    [Tooltip("What a new game starts with.")]
    [SerializeField] private List<InventoryItem> initialItems = new List<InventoryItem>();

    private bool isPlayerDead;

    /// <summary>The bag that is in use in this scene. Picked up and taken off items go there.</summary>
    public InventorySO CurrentInventoryData { get; private set; }
    public InventorySO SafeInventory => safeInventoryData;
    public InventorySO DungeonInventory => dungeonInventoryData;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isInDungeon = scene.name == DungeonScene;
        if (!isInDungeon && CurrentInventoryData == dungeonInventoryData)
        {
            if (!isPlayerDead)
            {
                dungeonInventoryData.TransferAllTo(safeInventoryData);
            }

            isPlayerDead = false;
        }

        CurrentInventoryData = isInDungeon ? dungeonInventoryData : safeInventoryData;
    }

    /// <summary>Uses up a consumable or puts on a piece of equipment.</summary>
    /// <returns>False if nothing happened. The item stays in its slot then.</returns>
    public bool Use(InventorySO bag, int index)
    {
        InventoryItem entry = bag.GetItemAt(index);
        if (!(entry.item is IItemAction action))
        {
            return false;
        }

        // Free the slot first, so a replaced weapon or armor piece can take it when the bag is full.
        bool isConsumed = entry.item is IDestroyableItem;
        if (isConsumed)
        {
            bag.RemoveItem(index, 1);
        }

        if (action.PerformAction(gameObject))
        {
            return true;
        }

        if (isConsumed)
        {
            bag.SetItemAt(index, entry.item, entry.quantity);
        }

        return false;
    }

    /// <summary>Puts the whole stack on the floor at the player's feet, which is never inside a wall.</summary>
    public void Drop(InventorySO bag, int index)
    {
        InventoryItem entry = bag.GetItemAt(index);
        if (entry.IsEmpty)
        {
            return;
        }

        Item dropped = Instantiate(pickupableItemPrefab, transform.position, Quaternion.identity).GetComponent<Item>();
        dropped.InventoryItem = entry.item;
        dropped.Quantity = entry.quantity;
        bag.RemoveItem(index, entry.quantity);
    }

    public void OnPlayerDeath()
    {
        isPlayerDead = true;
        dungeonInventoryData.Clear();
    }

    public void ResetForNewGame()
    {
        // The bag assets can contain leftover items from development.
        dungeonInventoryData.Clear();
        safeInventoryData.Clear();

        foreach (InventoryItem item in initialItems)
        {
            if (!item.IsEmpty)
            {
                safeInventoryData.AddItem(item);
            }
        }
    }

    public void LoadSafeInventory(SafeInventorySaveData inventoryData)
    {
        if (inventoryData == null)
        {
            Debug.LogWarning("InventoryController: LoadSafeInventory called with null data.", this);
            return;
        }

        safeInventoryData.Clear();

        foreach (var savedItem in inventoryData.items)
        {
            ItemSO item = itemDatabase.GetItem(savedItem.itemId);

            if (item == null)
            {
                Debug.LogWarning($"LoadSafeInventory Missing item: {savedItem.itemId}");
                continue;
            }

            safeInventoryData.SetItemAt(savedItem.slotIndex, item, savedItem.quantity);
        }
    }

    public void LoadDungeonInventory(DungeonInventorySaveData inventoryData)
    {
        if (inventoryData == null)
        {
            Debug.LogWarning("InventoryController: LoadDungeonInventory called with null data.", this);
            return;
        }

        dungeonInventoryData.Clear();

        foreach (var savedItem in inventoryData.items)
        {
            ItemSO item = itemDatabase.GetItem(savedItem.itemId);

            if (item == null)
            {
                Debug.LogWarning($"LoadDungeonInventory Missing item: {savedItem.itemId}");
                continue;
            }

            dungeonInventoryData.SetItemAt(savedItem.slotIndex, item, savedItem.quantity);
        }
    }
}
