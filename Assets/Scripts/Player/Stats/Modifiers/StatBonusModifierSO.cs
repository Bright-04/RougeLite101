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
        return StatText.BonusOf(stat, amount);
    }
}
