using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class ShopController : MonoBehaviour
{

    [Header("UI References")]
    [SerializeField]
    public ShopUI shopUI;

    public ShopInventorySO CurrentShopData { get; private set; }

    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private PlayerMoney playerMoney;

    //private void Awake()
    //{
    //    shopUI.OnClosingShop += CloseShop;
    //    shopUI.OnInitiateShopItemList += HandleShopItemList;
    //}

    //private void OnDestroy()
    //{
    //    shopUI.OnClosingShop -= CloseShop;
    //    shopUI.OnInitiateShopItemList -= HandleShopItemList;
    //}

    private void OnEnable()
    {
        shopUI.OnClosingShop += CloseShop;
        shopUI.OnInitiateShopItemList += HandleShopItemList;
        shopUI.OnBuyRequested += BuyItem;
        shopUI.OnSellRequested += SellItem;
    }

    private void OnDisable()
    {
        shopUI.OnClosingShop -= CloseShop;
        shopUI.OnInitiateShopItemList -= HandleShopItemList;
        shopUI.OnBuyRequested -= BuyItem;
        shopUI.OnSellRequested -= SellItem;
    }

    void Start()
    {
        // Đợi đến Start để đảm bảo InputManager đã Awake
        if (InputManager.Instance == null)
        {
            Debug.LogError("InputManager.Instance is null! Make sure InputManager prefab exists in the scene.");
            return;
        }
        //playerControls = InputManager.Instance.Controls;       
    }

    private void PrepareUI(ShopState currentState)
    {
        shopUI.OnShopItemDescriptionRequested -= HandleSellShopItemDescription;
        shopUI.OnShopItemDescriptionRequested -= HandleBuyShopItemDescription;
        if (currentState == ShopState.Buy)
        {
            shopUI.InitializedShopInventoryUI(CurrentShopData.GetListCount());
            shopUI.OnShopItemDescriptionRequested += HandleBuyShopItemDescription;
        }
        else if (currentState == ShopState.Sell)
        {
            shopUI.InitializedShopInventoryUI(inventoryController.CurrentInventoryData.GetNonEmptyItems().Count);
            shopUI.OnShopItemDescriptionRequested += HandleSellShopItemDescription;
        }
        
    }

    private void PrepareShopData(ShopState currentState)
    {
        StopListening();
        if (currentState == ShopState.Buy)
        {
            foreach (var item in CurrentShopData.GetCurrentShopInventoryState())
            {
                shopUI.UpdateData(item.Key, item.Value.item.ItemImage, item.Value.CurrentStock, item.Value.MaxStock);
            }
            CurrentShopData.OnShopInventoryUpdated += UpdateShopInventoryUI;
        }
        else if (currentState == ShopState.Sell)
        {
            ShowSellList();
            inventoryController.CurrentInventoryData.OnInventoryUpdated += UpdateInventoryUI;
        }
        
    }

    private void StopListening()
    {
        if (inventoryController != null)
        {
            inventoryController.CurrentInventoryData.OnInventoryUpdated -= UpdateInventoryUI;
        }

        if (CurrentShopData != null)
        {
            CurrentShopData.OnShopInventoryUpdated -= UpdateShopInventoryUI;
        }
    }

    private void UpdateInventoryUI(Dictionary<int, InventoryItem> inventoryState)
    {
        shopUI.ResetAllItems();
        ShowSellList();
    }

    // The sell list shows filled slots only, so its positions differ from bag slot numbers.
    private void ShowSellList()
    {
        var items = inventoryController.CurrentInventoryData.GetNonEmptyItems();
        for (int i = 0; i < items.Count; i++)
        {
            shopUI.UpdateData(i, items[i].item.ItemImage, items[i].quantity);
        }
    }

    private void UpdateShopInventoryUI(Dictionary<int, ShopItem> inventoryState)
    {
        shopUI.ResetAllItems();
        foreach (var item in inventoryState)
        {
            shopUI.UpdateData(item.Key, item.Value.item.ItemImage, item.Value.CurrentStock, item.Value.MaxStock);
        }
    }

    private void HandleShopItemList(ShopState currentState)
    {
        shopUI.ClearInventoryUI();
        PrepareUI(currentState);
        PrepareShopData(currentState);
    }

    private void HandleBuyShopItemDescription(int itemIndex)
    {
        ShopItem shopItem = CurrentShopData.GetItemAt(itemIndex);
        if (shopItem.IsEmpty)
        {
            shopUI.ResetSelection();
            return;
        }
        shopUI.SetupBuyAmount(shopItem.CurrentStock);

        ItemSO item = shopItem.item;
        string description = PrepareDescription(shopItem);
        shopUI.UpdateDescription(itemIndex, item.Name, description);
    }

    private void HandleSellShopItemDescription(int itemIndex)
    {
        InventoryItem shopItem = inventoryController.CurrentInventoryData.GetNonEmptyItems()[itemIndex];
        if (shopItem.IsEmpty)
        {
            shopUI.ResetSelection();
            return;
        }
        shopUI.SetupSellAmount(shopItem.quantity);

        ItemSO item = shopItem.item;
        string description = PrepareDescription(shopItem);
        shopUI.UpdateDescription(itemIndex, item.Name, description);
    }

    private string PrepareDescription(InventoryItem shopItem)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(shopItem.item.Description);
        sb.AppendLine();
        for (int i = 0; i < shopItem.item.modifiersData.Count; i++)
        {
            sb.Append($"{shopItem.item.modifiersData[i].StatModifier.ModifierName} " +
                $": {shopItem.item.modifiersData[i].value}");
            sb.AppendLine();
        }
        sb.AppendLine();
        sb.Append("Selling Price: " + shopItem.item.SellPrice);
        return sb.ToString();
    }

    private string PrepareDescription(ShopItem shopItem)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(shopItem.item.Description);
        sb.AppendLine();
        for (int i = 0; i < shopItem.item.modifiersData.Count; i++)
        {
            sb.Append($"{shopItem.item.modifiersData[i].StatModifier.ModifierName} " +
                $": {shopItem.item.modifiersData[i].value}");
            sb.AppendLine();
        }
        sb.AppendLine();
        sb.Append("Buying Price: " + shopItem.item.BuyPrice);
        return sb.ToString();
    }

    private void BuyItem(int itemIndex, int amount)
    {
        PurchaseResult result = ShopTransaction.TryBuy(
            CurrentShopData, itemIndex, amount, playerMoney, inventoryController.CurrentInventoryData);

        switch (result)
        {
            case PurchaseResult.Success:
                shopUI.ResetSelection(); // reset description
                SaveTrade();
                RefreshCurrentView();
                break;

            case PurchaseResult.NoRoom:
                ShowPurchaseProblem(itemIndex, "Not enough room in your bag.");
                break;

            case PurchaseResult.NotEnoughGold:
                ShowPurchaseProblem(itemIndex, "Not enough gold.");
                break;
        }
    }

    private void ShowPurchaseProblem(int itemIndex, string message)
    {
        ShopItem shopItem = CurrentShopData.GetItemAt(itemIndex);
        shopUI.UpdateDescription(itemIndex, shopItem.item.Name, $"<b>{message}</b>\n\n{PrepareDescription(shopItem)}");
    }

    private void SellItem(int itemIndex, int amount)
    {
        if (!ShopTransaction.TrySell(inventoryController.CurrentInventoryData, itemIndex, amount, playerMoney))
        {
            return;
        }

        shopUI.ResetSelection(); // reset description
        SaveTrade();
        RefreshCurrentView();
    }

    // The player and the shop go into the same save, so gold, items and stock always agree.
    private void SaveTrade()
    {
        SaveSystem.StoreShop(CurrentShopData);
        AutoSaveManager.TrySaveActiveSceneState();
    }

    private void RefreshCurrentView()
    {
        if (shopUI.CurrentState == ShopState.Buy)
        {
            HandleShopItemList(ShopState.Buy);
        }
        else if (shopUI.CurrentState == ShopState.Sell)
        {
            HandleShopItemList(ShopState.Sell);
        }
    }

    public void OpenShop(ShopInventorySO shopData,GameObject interactor)
    {
        if (!InputManager.Instance.IsUIActive())
        {
            CurrentShopData = shopData;
            inventoryController = interactor.GetComponent<InventoryController>();
            playerMoney = interactor.GetComponent<PlayerMoney>();
            if (inventoryController == null || playerMoney == null)
            {
                Debug.LogError("Interactor missing InventoryController or PlayerMoney");
                return;
            }
            //CurrentShopData.RestockAllItems();
            //CurrentShopData.CheckRestock();
            shopUI.ShowShop(CurrentShopData);    
            
            // Disable gameplay inputs
            InputManager.Instance.EnableUIMap();
            Debug.Log("OPEN Shop");
        }
    }

    public void CloseShop()
    {
        if (InputManager.Instance.IsUIActive())
        {
            shopUI.HideShop();
            StopListening();
            inventoryController = null;
            playerMoney = null;
            // Enable gameplay inputs
            InputManager.Instance.DisableUIMap();
            Debug.Log("CLOSE Shop");
        }
    }
}
