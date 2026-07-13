using System.Collections.Generic;
using UnityEngine;

/// <summary>One way an item or blessing can change the player. The item or blessing says by how much.</summary>
public abstract class PlayerStatModifierSO : ScriptableObject
{
    [SerializeField] private string modifierName;

    public string ModifierName => modifierName;

    public abstract void Apply(PlayerStats player, float amount);

    /// <summary>For example "Buff Crit Chance : 20%".</summary>
    public virtual string Describe(float amount)
    {
        return $"{modifierName} : {amount}";
    }

    public static void ApplyAll(IEnumerable<ModifierData> modifiers, GameObject character)
    {
        ApplyAll(modifiers, character, 1f);
    }

    public static void RemoveAll(IEnumerable<ModifierData> modifiers, GameObject character)
    {
        ApplyAll(modifiers, character, -1f);
    }

    private static void ApplyAll(IEnumerable<ModifierData> modifiers, GameObject character, float sign)
    {
        if (!character.TryGetComponent(out PlayerStats player))
        {
            return;
        }

        foreach (ModifierData data in modifiers)
        {
            if (data.statModifier != null)
            {
                data.statModifier.Apply(player, data.value * sign);
            }
        }
    }
}
