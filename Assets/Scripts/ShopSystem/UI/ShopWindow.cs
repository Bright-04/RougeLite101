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
    private List<int> filledSlots = new List<int>();

    private ShopInventorySO shop;
    private ShopStock stock;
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
    }

    public void Open(ShopInventorySO openedShop, ShopStock openedStock, GameObject customer)
    {
        if (UiWindow.IsAnyOpen)
        {
            return;
        }

        shop = openedShop;
        stock = openedStock;
        bag = customer.GetComponent<InventoryController>().CurrentInventoryData;
        money = customer.GetComponent<PlayerMoney>();
        titleText.text = shop.ShopName;
        window.Open();
        ShowList(false);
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
            descriptionText.text = shop.Greeting;
        }
    }

    private void Refresh()
    {
        filledSlots = bag.GetFilledSlots();
        int count = isSelling ? filledSlots.Count : stock.Goods.Count;

        while (slots.Count < count)
        {
            ItemSlotUI slot = Instantiate(slotPrefab, grid);
            slot.Clicked += clicked => Select(slots.IndexOf(clicked));
            slot.Submitted += chosen => GamepadFocus.GoToAction(chosen.gameObject, tradeButton);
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
                InventoryItem entry = bag.GetItemAt(filledSlots[i]);
                slots[i].Show(entry.item, entry.quantity.ToString());
            }
            else
            {
                slots[i].Show(stock.Goods[i].item, stock.Goods[i].stock.ToString());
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
            ? bag.GetItemAt(filledSlots[selectedIndex]).quantity
            : stock.Goods[selectedIndex].stock;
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
            int slotIndex = filledSlots[selectedIndex];
            if (ShopTransaction.TrySell(bag, slotIndex, amount, money))
            {
                // The next item moves up when a stack is gone. A second click must not sell that one.
                if (bag.GetItemAt(slotIndex).IsEmpty)
                {
                    selectedIndex = -1;
                }

                FinishTrade();
            }

            return;
        }

        switch (ShopTransaction.TryBuy(stock, selectedIndex, amount, money, bag))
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
        AudioPlayer.Play(Sound.Trade);
        SaveSystem.StoreShop(stock.ToSaveData(shop.ShopId));
        AutoSaveManager.SaveNow();
        Refresh();
    }
}
