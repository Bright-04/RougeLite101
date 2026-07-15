using RougeLite.Combat.Damage;
using UnityEngine;

/// <summary>An arrow or fireball from the player. It flies straight and hits the first enemy or wall.</summary>
public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [Tooltip("Seconds until it disappears.")]
    [SerializeField] private float lifetime = 5f;
    [Tooltip("Direction the sprite is drawn in: 0 is right, 180 is left.")]
    [SerializeField] private float spriteAngle;

    private PooledProjectile pooledProjectile;
    private Vector2 velocity;
    private int damage;
    private float timeLeft;
    private bool hasHit;

    private void Awake()
    {
        pooledProjectile = GetComponent<PooledProjectile>();
    }

    /// <summary>Flies with the projectile's own speed and lifetime.</summary>
    public void Launch(Vector2 direction, int hitDamage)
    {
        Launch(direction, hitDamage, speed, speed * lifetime);
    }

    /// <summary>Flies with the speed and range of the weapon that fired it.</summary>
    public void Launch(Vector2 direction, int hitDamage, float launchSpeed, float range)
    {
        direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
        velocity = direction * launchSpeed;
        damage = hitDamage;
        timeLeft = launchSpeed > 0f && range > 0f ? range / launchSpeed : lifetime;
        hasHit = false;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - spriteAngle);
    }

    private void Update()
    {
        transform.position += (Vector3)(velocity * Time.deltaTime);

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            Remove();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || other.CompareTag("Player"))
        {
            return;
        }

        if (other.TryGetComponent(out IDamageable target))
        {
            PlayerDamage.Hit(target, damage);
        }
        else if (other.isTrigger)
        {
            // Room areas, pickups and other projectiles do not stop it.
            return;
        }

        Remove();
    }

    private void Remove()
    {
        hasHit = true;

        // The pool adds its component after Awake, so look again before giving up on it.
        if (pooledProjectile != null || TryGetComponent(out pooledProjectile))
        {
            pooledProjectile.Release();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
