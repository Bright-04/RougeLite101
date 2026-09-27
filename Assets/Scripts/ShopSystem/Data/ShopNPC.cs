using UnityEngine;

public class ShopNPC : MonoBehaviour, IInteractable
{
    [SerializeField] private ShopInventorySO shopData;

    public void Interact(GameObject interactor)
    {
        FindAnyObjectByType<ShopWindow>().Open(shopData, interactor);
    }

    public string GetInteractionText(GameObject interactor)
    {
        return $"[F] Open {shopData.shopName}";
    }
}
