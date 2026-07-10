using System;
using UnityEngine;

/// <summary>
/// The player's stats and level.
/// A stat is its base value, plus growth for each level, plus temporary bonuses, kept within its limits.
/// </summary>
[Serializable]
public class StatSheet
{
    [SerializeField] private StatValues baseValues = new StatValues();
    [SerializeField] private StatValues growthPerLevel = new StatValues();

    [Header("Experience")]
    [SerializeField] private float firstLevelExperience = 10f;
    [Tooltip("Each level needs this many times more experience than the one before.")]
    [SerializeField] private float experienceGrowth = 1.5f;

    [NonSerialized] private StatValues bonuses = new StatValues();

    public StatSheet()
    {
    }

    public StatSheet(StatValues baseValues, StatValues growthPerLevel)
    {
        this.baseValues = baseValues;
        this.growthPerLevel = growthPerLevel;
    }

    public int Level { get; private set; }
    public float Experience { get; private set; }

    public float ExperienceToNextLevel
    {
        get
        {
            float needed = firstLevelExperience;
            for (int i = 0; i < Level; i++)
            {
                needed = Mathf.Round(needed * experienceGrowth);
            }

            return Mathf.Max(1f, needed);
        }
    }

    public float Get(StatType stat)
    {
        return Limit(stat, baseValues[stat] + growthPerLevel[stat] * Level + bonuses[stat]);
    }

    public void AddBonus(StatType stat, float amount)
    {
        bonuses[stat] += amount;
    }

    public void ClearBonuses()
    {
        bonuses = new StatValues();
    }

    /// <returns>The number of levels gained.</returns>
    public int GainExperience(float amount)
    {
        int levelBefore = Level;
        Experience += Mathf.Max(0f, amount);

        while (Experience >= ExperienceToNextLevel)
        {
            Experience -= ExperienceToNextLevel;
            Level++;
        }

        return Level - levelBefore;
    }

    public void SetProgress(int level, float experience)
    {
        Level = Mathf.Max(0, level);
        Experience = 0f;
        GainExperience(experience);
    }

    private static float Limit(StatType stat, float value)
    {
        switch (stat)
        {
            case StatType.CritChance:
                return Mathf.Clamp01(value);

            case StatType.MaxHealth:
            case StatType.MaxMana:
            case StatType.AttackDamage:
            case StatType.AbilityPower:
            case StatType.CritDamage:
                return Mathf.Max(1f, value);

            case StatType.ManaRegen:
            case StatType.Luck:
            case StatType.MoveSpeed:
                return Mathf.Max(0f, value);

            // Defense may go below zero, which makes hits hurt more.
            default:
                return value;
        }
    }
}
