using UnityEngine;

/// <summary>The rules for how hard enemies hit. Every enemy attack uses them.</summary>
public static class EnemyDamage
{
    /// <summary>
    /// Hurts the player if the target is the player. Damage follows the adaptive difficulty.
    /// Knockback and the red flash only happen when the hit really hurts.
    /// </summary>
    /// <returns>True if the target is the player, even if the player could not be hurt.</returns>
    public static bool Hit(GameObject target, float damage, bool isBoss, Transform source, float knockbackForce)
    {
        if (!target.TryGetComponent(out PlayerStats player))
        {
            return false;
        }

        DdaTelemetryService director = DdaTelemetryService.Instance;
        if (director != null)
        {
            damage = director.currentModifiers.ScaleDamage(damage, isBoss);
        }

        if (!player.TakeDamage(damage))
        {
            return true;
        }

        if (knockbackForce > 0f && target.TryGetComponent(out Knockback knockback))
        {
            knockback.GetKnockedBack(source, knockbackForce);
        }

        // The player runs the flash, so it still ends when the enemy or its projectile is gone.
        if (!player.IsDead && target.TryGetComponent(out Flash flash))
        {
            flash.StartCoroutine(flash.FlashRoutine());
        }

        return true;
    }
}
