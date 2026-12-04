using UnityEngine;
using System.Collections;
using TMPro;

public class Item : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public ItemSO InventoryItem { get; set; }

    [field: SerializeField]
    public int Quantity { get; set; } = 1;

    [SerializeField]
    private float duration = 0.3f;

    [SerializeField]
    private float targetSize = 1f;

    private SpriteRenderer spriteRenderer;

    private void Start()
    {      
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = InventoryItem.ItemImage;
        NormalizeSpriteSize();
    }

    // ===== IINTERACTABLE =====
    public void Interact(GameObject interactor)
    {
        InventoryController inventoryController = interactor.GetComponent<InventoryController>();
        if (inventoryController == null) return;

        var inventoryData = inventoryController.CurrentInventoryData;

        int reminder = inventoryData.AddItem(InventoryItem, Quantity);

        if (reminder < Quantity)
        {
            AudioPlayer.Play(Sound.PickUp);
        }

        if (reminder == 0)
        {
            DestroyItem();
        }
        else
        {
            Quantity = reminder;
        }
    }

    public string GetInteractionText(GameObject interactor)
    {
        InventoryController inventoryController = interactor.GetComponent<InventoryController>();

        if (inventoryController == null) return "";

        if(inventoryController.CurrentInventoryData.IsInventoryFull() == false)
        {
            return $"[F] Pick up {InventoryItem.Name}";
        }
        return "Inventory Full";
        
    }


    private void NormalizeSpriteSize()
    {
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            return;
        }

        Bounds bounds = spriteRenderer.sprite.bounds;

        float largestDimension = Mathf.Max(bounds.size.x, bounds.size.y);

        float scale = targetSize / largestDimension;

        transform.localScale = Vector3.one * scale;
    }

    public void DestroyItem()
    {
        GetComponent<Collider2D>().enabled = false;
        StartCoroutine(AnimateItemPickup());
    }

    private IEnumerator AnimateItemPickup()
    {
        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.zero;
        float currentTime = 0;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, endScale, currentTime / duration);
            yield return null;
        }
        Destroy(gameObject);
    }
}
