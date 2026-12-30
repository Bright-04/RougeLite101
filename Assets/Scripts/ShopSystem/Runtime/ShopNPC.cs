using UnityEngine;

/// <summary>Opens the shop. The goods stay the same until a run ends.</summary>
public class ShopNPC : MonoBehaviour, IInteractable
{
    [SerializeField] private ShopInventorySO shopData;

    private ShopStock stock;

    private void Awake()
    {
        ShopSaveData saved = SaveSystem.FindShop(shopData.ShopId);
        if (saved != null)
        {
            stock = shopData.LoadStock(saved);
            return;
        }

        stock = shopData.CreateStock(() => Random.value);
        SaveSystem.StoreShop(stock.ToSaveData(shopData.ShopId));
        SaveSystem.Write();
    }

    public void Interact(GameObject interactor)
    {
        FindAnyObjectByType<ShopWindow>().Open(shopData, stock, interactor);
    }

    public string GetInteractionText(GameObject interactor)
    {
        return $"{ActiveInput.InteractKey} Open {shopData.ShopName}";
    }
}
