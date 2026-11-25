using UnityEngine;

/// <summary>Walks or flies to a place, around walls and obstacles. The enemy's AI chooses the place.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMover : MonoBehaviour, IEnemyBehaviour
{
    private const float ArrivalDistance = 0.08f;

    // Slightly smaller than the body, so a body that touches a wall can still walk along it.
    private const float RadiusFactor = 0.9f;

    [SerializeField, Min(0f)] private float moveSpeed = 2f;
    [Tooltip("Half the width the enemy needs. 0 uses the solid collider.")]
    [SerializeField, Min(0f)] private float bodyRadius;

    [Header("Flying")]
    [Tooltip("How far the enemy bobs up and down while it moves. 0 for enemies that walk.")]
    [SerializeField, Min(0f)] private float hoverHeight;
    [SerializeField, Min(0f)] private float hoverSpeed = 2f;

    private Rigidbody2D body;
    private Knockback knockback;
    private Vector2 bodyCenter;
    private float hoverStart;
    private float speedFactor = 1f;

    public bool HasTarget { get; private set; }
    public Vector2 Target { get; private set; }

    /// <summary>The direction of the last step. Differs from the target's direction on the way around a corner.</summary>
    public Vector2 Direction { get; private set; }

    public float Speed => moveSpeed * speedFactor * Slowdown;

    /// <summary>1 is no slowdown, 0.5 is half speed.</summary>
    public float Slowdown { get; set; } = 1f;

    public float BodyRadius => bodyRadius;

    /// <summary>The middle of the solid body.</summary>
    public Vector2 Center => body.position + bodyCenter;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        knockback = GetComponent<Knockback>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        hoverStart = Random.Range(0f, Mathf.PI * 2f);

        (Vector2 center, float radius) = SpawnRules.BodyOf(gameObject);
        bodyCenter = center;
        if (bodyRadius <= 0f)
        {
            bodyRadius = radius;
        }
    }

    /// <param name="target">Where the middle of the body should go.</param>
    /// <param name="speed">1 is the enemy's normal speed.</param>
    public void MoveTo(Vector2 target, float speed = 1f)
    {
        Target = target;
        speedFactor = Mathf.Max(0f, speed);
        HasTarget = true;
    }

    public void Stop()
    {
        HasTarget = false;
    }

    /// <summary>Puts the middle of the body somewhere else at once.</summary>
    public void PlaceAt(Vector2 center)
    {
        body.position = center - bodyCenter;
        transform.position = body.position;
    }

    private void FixedUpdate()
    {
        if (!HasTarget || (knockback != null && knockback.gettingKnockedBack))
        {
            return;
        }

        if (Vector2.Distance(Center, Target) <= ArrivalDistance)
        {
            Stop();
            return;
        }

        Vector2 point = FloorNavigation.NextPoint(Center, Target, bodyRadius * RadiusFactor);
        Vector2 step = Vector2.MoveTowards(Center, point, Speed * Time.fixedDeltaTime) - Center;
        Direction = step.normalized;
        body.MovePosition(body.position + step + Hover());
    }

    private Vector2 Hover()
    {
        // The derivative of a sine, so the bobbing never moves the enemy away for good.
        float change = Mathf.Cos(Time.time * hoverSpeed + hoverStart) * hoverSpeed * hoverHeight;
        return new Vector2(0f, change * Time.fixedDeltaTime);
    }
}
