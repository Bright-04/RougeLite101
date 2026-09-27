using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Buying from a shop and selling from the bag that is in use.</summary>
public class ShopWindow : MonoBehaviour
{
    [SerializeField] private UiWindow window;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button buyTab;
    [SerializeField] private Button sellTab;
    [SerializeField] private ItemSlotUI slotPrefab;
    [SerializeField] private Transform grid;

    [Header("Selected item")]
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private GameObject trade;
    [SerializeField] private Button lessButton;
    [SerializeField] private Button moreButton;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private Button tradeButton;
    [SerializeField] private TMP_Text tradeText;

    private readonly List<ItemSlotUI> slots = new List<ItemSlotUI>();

    private ShopInventorySO shop;
    private InventorySO bag;
    private PlayerMoney money;
    private bool isSelling;
    private int selectedIndex = -1;
    private int amount = 1;

    private void Awake()
    {
        buyTab.onClick.AddListener(() => ShowList(false));
        sellTab.onClick.AddListener(() => ShowList(true));
        lessButton.onClick.AddListener(() => SetAmount(amount - 1));
        moreButton.onClick.AddListener(() => SetAmount(amount + 1));
        tradeButton.onClick.AddListener(Trade);
        window.Closed += StopListening;
    }

    private void OnDestroy()
    {
        StopListening();
    }

    public void Open(ShopInventorySO openedShop, GameObject customer)
    {
        if (UiWindow.IsAnyOpen)
        {
            return;
        }

        shop = openedShop;
        bag = customer.GetComponent<InventoryController>().CurrentInventoryData;
        money = customer.GetComponent<PlayerMoney>();
        titleText.text = shop.shopName;

        // The shop can get new stock while the player looks at it.
        shop.OnShopInventoryUpdated += OnStockChanged;
        window.Open();
        ShowList(false);
    }

    private void StopListening()
    {
        if (shop != null)
        {
            shop.OnShopInventoryUpdated -= OnStockChanged;
        }
    }

    private void OnStockChanged(Dictionary<int, ShopItem> stock)
    {
        Refresh();
    }

    private void ShowList(bool selling)
    {
        isSelling = selling;
        buyTab.interactable = isSelling;
        sellTab.interactable = !isSelling;
        selectedIndex = -1;
        Refresh();
        if (selectedIndex < 0)
        {
            descriptionText.text = shop.greeting;
        }
    }

    private void Refresh()
    {
        List<InventoryItem> filledSlots = bag.GetNonEmptyItems();
        int count = isSelling ? filledSlots.Count : shop.items.Count;

        while (slots.Count < count)
        {
            ItemSlotUI slot = Instantiate(slotPrefab, grid);
            slot.Clicked += clicked => Select(slots.IndexOf(clicked));
            slots.Add(slot);
        }

        for (int i = 0; i < slots.Count; i++)
        {
            if (i >= count)
            {
                slots[i].Show(null);
            }
            else if (isSelling)
            {
                slots[i].Show(filledSlots[i].item, filledSlots[i].quantity.ToString());
            }
            else
            {
                slots[i].Show(shop.items[i].item, shop.items[i].CurrentStock.ToString());
            }

            slots[i].gameObject.SetActive(slots[i].Item != null);
        }

        Select(selectedIndex);
    }

    private void Select(int index)
    {
        bool isValid = index >= 0 && index < slots.Count && slots[index].Item != null;
        selectedIndex = isValid ? index : -1;
        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].SetSelected(i == selectedIndex);
        }

        ItemSO item = isValid ? slots[index].Item : null;
        icon.enabled = isValid;
        icon.sprite = isValid ? item.ItemImage : null;
        nameText.text = isValid ? item.Name : "";
        descriptionText.text = isValid ? item.DescribeWithModifiers() : "Choose an item.";
        trade.SetActive(isValid);
        if (isValid)
        {
            SetAmount(1);
        }
    }

    private void SetAmount(int newAmount)
    {
        int available = isSelling
            ? bag.GetNonEmptyItems()[selectedIndex].quantity
            : shop.items[selectedIndex].CurrentStock;
        amount = Mathf.Clamp(newAmount, 1, Mathf.Max(1, available));

        ItemSO item = slots[selectedIndex].Item;
        int price = (isSelling ? item.SellPrice : item.BuyPrice) * amount;
        amountText.text = amount.ToString();
        lessButton.interactable = amount > 1;
        moreButton.interactable = amount < available;
        tradeButton.interactable = available > 0;
        tradeText.text = available <= 0 ? "Sold out" : $"{(isSelling ? "Sell" : "Buy")} for {price}";
    }

    private void Trade()
    {
        if (isSelling)
        {
            int filledSlots = bag.GetNonEmptyItems().Count;
            if (ShopTransaction.TrySell(bag, selectedIndex, amount, money))
            {
                // The next item moves up when a stack is gone. A second click must not sell that one.
                if (bag.GetNonEmptyItems().Count < filledSlots)
                {
                    selectedIndex = -1;
                }

                FinishTrade();
            }

            return;
        }

        switch (ShopTransaction.TryBuy(shop, selectedIndex, amount, money, bag))
        {
            case PurchaseResult.Success:
                FinishTrade();
                break;

            case PurchaseResult.NoRoom:
                descriptionText.text = "There is no room in your bag.";
                break;

            case PurchaseResult.NotEnoughGold:
                descriptionText.text = "You don't have enough gold.";
                break;
        }
    }

    // The player and the shop go into the same save, so gold, items and stock always agree.
    private void FinishTrade()
    {
        SaveSystem.StoreShop(shop);
        AutoSaveManager.TrySaveActiveSceneState();
        Refresh();
    }
}
