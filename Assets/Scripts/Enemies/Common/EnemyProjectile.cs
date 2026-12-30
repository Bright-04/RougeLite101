using UnityEngine;

/// <summary>
/// Moves an enemy projectile in a straight line until its middle reaches a wall.
/// EnemyHitbox on the same object does the damage.
/// </summary>
[RequireComponent(typeof(EnemyHitbox))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private Sound launchSound;

    [Header("Sprite")]
    [SerializeField] private bool turnsToDirection;
    [Tooltip("Direction the sprite is drawn in: 0 is right, 90 is up, 180 is left.")]
    [SerializeField] private float spriteAngle;

    private Vector2 velocity;

    /// <summary>Flies with the projectile's own speed.</summary>
    public void Launch(Vector2 direction)
    {
        Launch(direction, speed);
    }

    /// <summary>Flies with the speed the attacker chooses.</summary>
    public void Launch(Vector2 direction, float launchSpeed)
    {
        direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
        velocity = direction * launchSpeed;
        AudioPlayer.Play(launchSound);

        if (turnsToDirection)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle - spriteAngle);
        }
    }

    private void Update()
    {
        Vector2 position = transform.position;
        Vector2 newPosition = position + velocity * Time.deltaTime;
        if (Walls.AreBetween(position, newPosition))
        {
            Destroy(gameObject);
            return;
        }

        transform.position = newPosition;
    }
}
