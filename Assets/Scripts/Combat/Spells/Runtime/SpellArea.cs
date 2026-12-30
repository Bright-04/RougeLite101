using System.Collections.Generic;
using RougeLite.Combat.Damage;
using UnityEngine;

/// <summary>Hits everything in a circle once.</summary>
public static class SpellArea
{
    /// <returns>All targets in the circle.</returns>
    public static IReadOnlyCollection<IDamageable> Strike(Vector2 center, float radius, HitDamage damage)
    {
        HashSet<IDamageable> targets = new HashSet<IDamageable>();
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius))
        {
            if (hit.TryGetComponent(out IDamageable target) && targets.Add(target))
            {
                PlayerDamage.Hit(target, damage);
            }
        }

        return targets;
    }
}
