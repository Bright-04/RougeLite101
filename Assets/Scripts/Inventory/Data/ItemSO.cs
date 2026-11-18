using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class ItemSO : ScriptableObject
{
    [field: SerializeField]
    public bool IsStackable { get; set; }

    /// <summary>
    /// Runtime-only identity for the loaded ScriptableObject instance.
    /// This is backed by GetInstanceID and must not be used for save/load persistence.
    /// </summary>
    public int ID => GetInstanceID();

    [field: SerializeField]
    public string ItemId { get; set; }

    [Tooltip("Ids of items that this one replaced. Old saves still hold them.")]
    [SerializeField]
    private string[] formerIds = Array.Empty<string>();

    public IReadOnlyList<string> FormerIds => formerIds;

    [field: SerializeField]
    public int MaxStackSize { get; set; } = 1;

    [field: SerializeField]
    public string Name { get; set; }

    [field: SerializeField]
    [field: TextArea]
    public string Description { get; set; }

    [field: SerializeField]
    public Sprite ItemImage { get; set; }

    [SerializeField]
    public List<ModifierData> modifiersData = new List<ModifierData>();

    [SerializeField]
    private Rarity rarity;

    public Rarity Rarity => rarity;

    [field: SerializeField]
    public int BuyPrice { get; private set; } = 100;

    [field: SerializeField]
    public int SellPrice { get; private set; } = 50;

    /// <summary>The item's text, what it can do, and one line for each stat it changes.</summary>
    public string DescribeWithModifiers()
    {
        // Many texts only repeat the name, which already stands above them.
        bool isTextUseful = !string.Equals(Description.Trim(), Name.Trim(), StringComparison.OrdinalIgnoreCase);
        string[] parts = { isTextUseful ? Description.Trim() : "", DescribeAbilities(), PlayerStatModifierSO.DescribeAll(modifiersData) };
        string text = string.Join("\n", parts.Where(part => part.Length > 0));
        return text.Length > 0 ? text : "No bonus.";
    }

    protected virtual string DescribeAbilities()
    {
        return "";
    }
}

[Serializable]
public class ModifierData
{
    public PlayerStatModifierSO statModifier;
    public float value;
}

public interface IDestroyableItem
{

}

public interface IItemAction
{
    public string ActionName { get; }
    //public AudioClip actionSFX { get; }
    bool PerformAction(GameObject character);
}
