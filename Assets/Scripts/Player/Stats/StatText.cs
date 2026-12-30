using System.Globalization;

/// <summary>How stats are written for the player.</summary>
public static class StatText
{
    public static string NameOf(StatType stat)
    {
        switch (stat)
        {
            case StatType.MaxHealth: return "Health";
            case StatType.MaxMana: return "Mana";
            case StatType.ManaRegen: return "Mana per second";
            case StatType.AttackDamage: return "Attack damage";
            case StatType.AbilityPower: return "Ability power";
            case StatType.Defense: return "Defense";
            case StatType.CritChance: return "Crit chance";
            case StatType.CritDamage: return "Crit damage";
            case StatType.Luck: return "Luck";
            case StatType.MoveSpeed: return "Speed";
            default: return stat.ToString();
        }
    }

    /// <summary>For example "20%" for a crit chance of 0.2.</summary>
    public static string ValueOf(StatType stat, float value)
    {
        bool isShare = stat == StatType.CritChance || stat == StatType.CritDamage;
        return isShare
            ? (value * 100f).ToString("0", CultureInfo.InvariantCulture) + "%"
            : value.ToString("0.#", CultureInfo.InvariantCulture);
    }

    /// <summary>For example "+20% Crit chance" or "-50 Health".</summary>
    public static string BonusOf(StatType stat, float amount)
    {
        return $"{(amount >= 0f ? "+" : "")}{ValueOf(stat, amount)} {NameOf(stat)}";
    }
}
