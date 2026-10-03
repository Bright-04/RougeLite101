using System.Collections.Generic;
using RougeLite.Combat.Damage;
using UnityEngine;

/// <summary>A lightning strike that hurts every enemy around it once.</summary>
public class LightningSpell : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.5f;
    [SerializeField] private float radius = 1f;

    public void Strike(HitDamage damage)
    {
        HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, radius))
        {
            if (hit.TryGetComponent(out IDamageable target) && alreadyHit.Add(target))
            {
                PlayerDamage.Hit(target, damage);
            }
        }

        Destroy(gameObject, lifetime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
