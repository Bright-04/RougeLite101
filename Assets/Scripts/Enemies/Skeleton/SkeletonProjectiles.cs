using UnityEngine;
using System.Collections;

using RougeLite.Combat.Damage;
public class SkeletonProjectile : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float lifetime = 5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            IDamageable damageable = other.GetComponent<IDamageable>();

            if (damageable != null)
            {
                float multiplier = DdaTelemetryService.Instance != null ? DdaTelemetryService.Instance.currentModifiers.DamageMultiplier : 1f;
                float actualDamage = Mathf.Max(damage, 25f) * multiplier;
                damageable.TakeDamage((int)actualDamage);
            }

            Destroy(gameObject);
        }
    }
}