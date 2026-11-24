using RougeLite.Combat.Damage;
using UnityEngine;

/// <summary>An arrow or fireball from the player. It flies straight and hits the first enemy or wall.</summary>
public class PlayerProjectile : MonoBehaviour, ISpellEffect
{
    private const float HandHeight = 0.5f;

    [SerializeField] private float speed = 15f;
    [Tooltip("Seconds until it disappears.")]
    [SerializeField] private float lifetime = 5f;
    [Tooltip("Direction the sprite is drawn in: 0 is right, 180 is left.")]
    [SerializeField] private float spriteAngle;

    private PooledProjectile pooledProjectile;
    private Vector2 velocity;
    private Vector2 lastPosition;
    private HitDamage damage;
    private float timeLeft;
    private bool hasHit;

    private void Awake()
    {
        pooledProjectile = GetComponent<PooledProjectile>();
    }

    /// <summary>Flies with the projectile's own speed and lifetime.</summary>
    public void Launch(Vector2 direction, HitDamage hitDamage)
    {
        Launch(direction, hitDamage, speed, speed * lifetime);
    }

    /// <summary>Flies from the player's hand to the aim, as a spell.</summary>
    public void Cast(Vector2 aim, HitDamage hitDamage)
    {
        transform.position += Vector3.up * HandHeight;
        Launch(aim - (Vector2)transform.position, hitDamage);
    }

    /// <summary>Flies with the speed and range of the weapon that fired it.</summary>
    public void Launch(Vector2 direction, HitDamage hitDamage, float launchSpeed, float range)
    {
        direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
        velocity = direction * launchSpeed;
        damage = hitDamage;
        timeLeft = launchSpeed > 0f && range > 0f ? range / launchSpeed : lifetime;
        hasHit = false;

        // The first check starts in the player, because the tip of the weapon can reach into a wall.
        lastPosition = PlayerMovement.Instance != null ? PlayerMovement.Instance.Body.bounds.center : transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - spriteAngle);
    }

    private void Update()
    {
        transform.position += (Vector3)(velocity * Time.deltaTime);
        if (Walls.AreBetween(lastPosition, transform.position))
        {
            Remove();
            return;
        }

        lastPosition = transform.position;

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
        else if (other.isTrigger || other.GetComponentInParent<IDamageable>() != null || Walls.Contain(other))
        {
            // Pickups and other shots do not stop it. An enemy's feet are not its hit area,
            // and walls only count once the middle of the projectile reaches them.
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
