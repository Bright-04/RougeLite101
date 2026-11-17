using RougeLite.Combat.Damage;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>The rules for how hard the player hits. Every player attack uses them.</summary>
public static class PlayerDamage
{
    /// <summary>A hit of the player that really hurt its target.</summary>
    public static event Action<IDamageable, HitDamage> Landed;

    /// <summary>Weapon damage plus the weapon's share of the attack damage, then a chance to crit.</summary>
    public static HitDamage Weapon(WeaponDefinitionSO weapon, PlayerStats player)
    {
        return player != null
            ? Weapon(weapon.Damage, weapon.AttackDamageShare, player.Sheet, Random.value)
            : new HitDamage(Mathf.Max(1, weapon.Damage));
    }

    /// <param name="attackDamageShare">How much of the player's attack damage one hit adds. 1 is all of it.</param>
    /// <param name="roll">From 0 to 1. The hit is critical when this is below the crit chance.</param>
    public static HitDamage Weapon(float weaponDamage, float attackDamageShare, StatSheet sheet, float roll)
    {
        float damage = weaponDamage + sheet.Get(StatType.AttackDamage) * attackDamageShare;
        bool isCritical = roll < sheet.Get(StatType.CritChance);
        if (isCritical)
        {
            damage *= sheet.Get(StatType.CritDamage);
        }

        return new HitDamage(Mathf.Max(1, Mathf.RoundToInt(damage)), isCritical);
    }

    /// <summary>Spell damage plus ability power. Spells never crit.</summary>
    public static HitDamage Spell(float spellDamage, StatSheet sheet)
    {
        return new HitDamage(Mathf.Max(1, Mathf.RoundToInt(spellDamage + sheet.Get(StatType.AbilityPower))));
    }

    /// <summary>Damages a target. If that worked, the hit effects hear about it.</summary>
    public static void Hit(IDamageable target, HitDamage damage)
    {
        if (!target.TakeDamage(damage.Amount))
        {
            return;
        }

        Landed?.Invoke(target, damage);
    }
}
