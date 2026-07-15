using RougeLite.Combat.Damage;
using UnityEngine;

/// <summary>The rules for how hard the player hits. Every player attack uses them.</summary>
public static class PlayerDamage
{
    /// <summary>Weapon damage plus attack damage, then a chance to crit.</summary>
    public static int Weapon(float weaponDamage, PlayerStats player)
    {
        return player != null
            ? Weapon(weaponDamage, player.Sheet, Random.value)
            : Mathf.Max(1, Mathf.RoundToInt(weaponDamage));
    }

    /// <param name="roll">From 0 to 1. The hit is critical when this is below the crit chance.</param>
    public static int Weapon(float weaponDamage, StatSheet sheet, float roll)
    {
        float damage = weaponDamage + sheet.Get(StatType.AttackDamage);
        if (roll < sheet.Get(StatType.CritChance))
        {
            damage *= sheet.Get(StatType.CritDamage);
        }

        return Mathf.Max(1, Mathf.RoundToInt(damage));
    }

    /// <summary>Spell damage plus ability power. Spells never crit.</summary>
    public static int Spell(float spellDamage, StatSheet sheet)
    {
        return Mathf.Max(1, Mathf.RoundToInt(spellDamage + sheet.Get(StatType.AbilityPower)));
    }

    /// <summary>Damages a target and tells the adaptive difficulty about it.</summary>
    public static void Hit(IDamageable target, int damage)
    {
        target.TakeDamage(damage);
        DdaTelemetryService.Instance?.RecordDamageDealt(damage);
    }
}
