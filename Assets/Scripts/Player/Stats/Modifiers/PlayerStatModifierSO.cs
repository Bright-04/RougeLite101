using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>One way an item or blessing can change the player. The item or blessing says by how much.</summary>
public abstract class PlayerStatModifierSO : ScriptableObject
{
    public abstract void Apply(PlayerStats player, float amount);

    /// <summary>For example "+20% Crit chance".</summary>
    public abstract string Describe(float amount);

    /// <summary>One line for each change.</summary>
    public static string DescribeAll(IEnumerable<ModifierData> modifiers)
    {
        return string.Join("\n", modifiers
            .Where(data => data.statModifier != null)
            .Select(data => data.statModifier.Describe(data.value)));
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
