using UnityEngine;
using UnityEngine.Serialization;

/// <summary>Hurts the player once on touch. Used by enemy projectiles and by attacks that leave a hit area behind.</summary>
public class EnemyHitbox : MonoBehaviour
{
    [FormerlySerializedAs("damageAmount")]
    [SerializeField, Min(0f)] private float damage = 10f;
    [SerializeField, Min(0f)] private float knockbackForce;
    [Tooltip("Boss attacks follow the adaptive difficulty over a narrower range.")]
    [SerializeField] private bool isBossAttack;
    [SerializeField] private bool destroyOnHit = true;
    [Tooltip("Seconds until it disappears. 0 means something else removes it.")]
    [SerializeField, Min(0f)] private float lifetime;

    private bool hasHit;

    private void Start()
    {
        if (lifetime > 0f)
        {
            Destroy(gameObject, lifetime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || !EnemyDamage.Hit(other.gameObject, damage, isBossAttack, transform, knockbackForce))
        {
            return;
        }

        hasHit = true;
        if (destroyOnHit)
        {
            Destroy(gameObject);
        }
    }

    // Called by an animation event at the end of the arrow strike.
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
