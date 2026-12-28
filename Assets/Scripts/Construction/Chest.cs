using System.Collections;
using UnityEngine;

/// <summary>Drops one item from its loot table. Better chests and luck make rare items more likely.</summary>
public class Chest : MonoBehaviour, IInteractable
{
    // Percent for each rarity from Common to Legendary.
    private static readonly float[] Tier1Chances = { 50f, 30f, 15f, 4.5f, 0.5f };
    private static readonly float[] Tier2Chances = { 40f, 30f, 20f, 9f, 1f };
    private static readonly float[] Tier3Chances = { 20f, 30f, 30f, 17f, 3f };

    [Header("Chest Settings")]
    [SerializeField] private GameObject pickableItemPrefab;
    [SerializeField] private LootTableSO loot;
    [SerializeField] private ChestTier chestTier = ChestTier.Tier1;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string openTriggerName = "Open";
    [SerializeField] private float dropDelay = 0.4f;

    private bool opened;

    public LootTableSO Loot => loot;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    public void Interact(GameObject interactor)
    {
        if (!opened)
        {
            opened = true;
            AudioPlayer.Play(Sound.ChestOpen);
            StartCoroutine(Open(interactor.GetComponent<PlayerStats>()));
        }
    }

    public string GetInteractionText(GameObject interactor)
    {
        return opened ? "" : $"{ActiveInput.InteractKey} Open Chest";
    }

    /// <param name="roll">From 0 to 1. The higher, the rarer.</param>
    public static Rarity RarityFor(ChestTier tier, float roll)
    {
        float[] chances = ChancesOf(tier);
        float percent = roll * 100f;
        for (int rarity = 0; rarity < chances.Length - 1; rarity++)
        {
            percent -= chances[rarity];
            if (percent < 0f)
            {
                return (Rarity)rarity;
            }
        }

        return Rarity.Legendary;
    }

    private static float[] ChancesOf(ChestTier tier)
    {
        switch (tier)
        {
            case ChestTier.Tier3: return Tier3Chances;
            case ChestTier.Tier2: return Tier2Chances;
            default: return Tier1Chances;
        }
    }

    private IEnumerator Open(PlayerStats player)
    {
        if (animator != null)
        {
            animator.SetTrigger(openTriggerName);
        }

        yield return new WaitForSeconds(dropDelay);
        Drop(player != null ? player.Get(StatType.Luck) : 0f);
    }

    private void Drop(float luck)
    {
        // Every point of luck gives another try. The best one counts.
        float roll = Random.value;
        for (int i = 0; i < Mathf.FloorToInt(luck); i++)
        {
            roll = Mathf.Max(roll, Random.value);
        }

        Item item = Instantiate(pickableItemPrefab, transform.position, Quaternion.identity).GetComponent<Item>();
        item.InventoryItem = loot.Pick(RarityFor(chestTier, roll), Random.value, Random.value);
        item.Quantity = 1;
    }
}
