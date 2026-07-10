using System;
using UnityEngine;

/// <summary>One number for each stat.</summary>
[Serializable]
public class StatValues
{
    [SerializeField] private float maxHealth;
    [SerializeField] private float maxMana;
    [SerializeField] private float manaRegen;
    [SerializeField] private float attackDamage;
    [SerializeField] private float abilityPower;
    [SerializeField] private float defense;
    [Tooltip("0.1 is 10%.")]
    [SerializeField] private float critChance;
    [Tooltip("1.5 means a critical hit deals 1.5x damage.")]
    [SerializeField] private float critDamage;
    [SerializeField] private float luck;
    [SerializeField] private float moveSpeed;

    public float this[StatType stat]
    {
        get => Field(stat);
        set => Field(stat) = value;
    }

    private ref float Field(StatType stat)
    {
        switch (stat)
        {
            case StatType.MaxHealth: return ref maxHealth;
            case StatType.MaxMana: return ref maxMana;
            case StatType.ManaRegen: return ref manaRegen;
            case StatType.AttackDamage: return ref attackDamage;
            case StatType.AbilityPower: return ref abilityPower;
            case StatType.Defense: return ref defense;
            case StatType.CritChance: return ref critChance;
            case StatType.CritDamage: return ref critDamage;
            case StatType.Luck: return ref luck;
            case StatType.MoveSpeed: return ref moveSpeed;
            default: throw new ArgumentOutOfRangeException(nameof(stat), stat, null);
        }
    }
}
