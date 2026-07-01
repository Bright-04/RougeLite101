using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField]
    private ShopInventorySO[] shops;

    private void Awake()
    {
        foreach (var shop in shops)
        {
            ShopSaveData data = SaveSystem.FindShop(shop.ShopId);

            if (data != null)
            {
                shop.LoadFromData(data);
            }
            else
            {
                shop.StartFresh(System.DateTime.UtcNow);
            }
        }
    }

    private void Update()
    {
        foreach (var shop in shops)
        {
            shop.CheckRestock(System.DateTime.UtcNow);
        }
    }

    private void OnApplicationQuit()
    {
        SaveAllShops();
    }

    public void SaveAllShops()
    {
        foreach (var shop in shops)
        {
            SaveSystem.StoreShop(shop);
        }

        SaveSystem.Write();
    }
}
