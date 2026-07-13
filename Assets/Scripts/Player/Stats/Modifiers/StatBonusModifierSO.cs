using UnityEngine;

/// <summary>Raises or lowers one stat.</summary>
[CreateAssetMenu(fileName = "NewStatBonus", menuName = "StatModifier/Stat Bonus")]
public class StatBonusModifierSO : PlayerStatModifierSO
{
    [SerializeField] private StatType stat;

    public StatType Stat => stat;

    public override void Apply(PlayerStats player, float amount)
    {
        player.AddBonus(stat, amount);
    }

    public override string Describe(float amount)
    {
        return stat == StatType.CritChance || stat == StatType.CritDamage
            ? $"{ModifierName} : {amount * 100f:0}%"
            : base.Describe(amount);
    }
}
