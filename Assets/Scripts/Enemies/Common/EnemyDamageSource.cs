using UnityEngine;

/// <summary>Hurts the player while touching the enemy's body.</summary>
public class EnemyDamageSource : MonoBehaviour, IEnemyBehaviour
{
    [SerializeField, Min(0f)] private float damageAmount = 10f;
    [Tooltip("Seconds between hits while the player keeps touching.")]
    [SerializeField, Min(0f)] private float damageCooldown = 0.5f;
    [SerializeField, Min(0f)] private float knockbackForce = 10f;

    private bool isBoss;
    private float nextHitTime;

    private void Awake()
    {
        isBoss = GetComponent<BossHealth>() != null;
    }

    private void OnTriggerEnter2D(Collider2D other) => TryHit(other.gameObject);

    private void OnTriggerStay2D(Collider2D other) => TryHit(other.gameObject);

    private void OnCollisionEnter2D(Collision2D collision) => TryHit(collision.gameObject);

    private void OnCollisionStay2D(Collision2D collision) => TryHit(collision.gameObject);

    // Unity also reports touches to disabled components, for example after the enemy has died.
    private void TryHit(GameObject target)
    {
        if (!enabled || Time.time < nextHitTime)
        {
            return;
        }

        if (EnemyDamage.Hit(target, damageAmount, isBoss, transform, knockbackForce))
        {
            nextHitTime = Time.time + damageCooldown;
        }
    }
}
