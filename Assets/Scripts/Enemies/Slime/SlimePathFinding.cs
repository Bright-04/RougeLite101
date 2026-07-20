using UnityEngine;

/// <summary>Walks to a position in a straight line and steers around obstacles.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class SlimePathFinding : MonoBehaviour, IEnemyBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float arrivalDistance = 0.08f;

    [Header("Obstacle Avoidance")]
    [SerializeField] private float obstacleDetectionDistance = 0.8f;
    [SerializeField] private float avoidanceForce = 3f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private int rayCount = 7;

    [SerializeField] private float navigationProbeRadius = 0.16f;

    private Rigidbody2D rb;
    private Collider2D selfCollider;
    private Knockback knockback;
    private DungeonNavigationProvider navigationProvider;
    private float speedMultiplier = 1f;

    public bool HasTarget { get; private set; }
    public Vector2 TargetPosition { get; private set; }
    public float CurrentSpeed => moveSpeed * speedMultiplier;

    private void Awake()
    {
        knockback = GetComponent<Knockback>();
        rb = GetComponent<Rigidbody2D>();
        selfCollider = GetComponent<Collider2D>();
        navigationProvider = DungeonNavigationProvider.FindOrCreate();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (obstacleLayer == 0)
        {
            obstacleLayer = LayerMask.GetMask("InvisibleWall", "Obstacle", "Environment");
        }
    }

    private void FixedUpdate()
    {
        if (!HasTarget || (knockback != null && knockback.gettingKnockedBack))
        {
            return;
        }

        Vector2 toTarget = TargetPosition - rb.position;
        float distanceToTarget = toTarget.magnitude;
        if (distanceToTarget <= arrivalDistance)
        {
            StopMoving();
            return;
        }

        Vector2 desiredDirection = toTarget / Mathf.Max(distanceToTarget, 0.0001f);
        Vector2 unstuckDirection = CheckIfStuck();
        Vector2 avoidance = CalculateObstacleAvoidance(desiredDirection);

        Vector2 adjustedAvoidance = AdjustAvoidance(desiredDirection, avoidance);
        Vector2 finalDirection;
        if (unstuckDirection != Vector2.zero)
        {
            finalDirection = (desiredDirection + unstuckDirection * 0.6f + adjustedAvoidance * 0.25f).normalized;
        }
        else
        {
            finalDirection = (desiredDirection + adjustedAvoidance * 0.4f).normalized;
        }

        // Avoiding a wall must never turn the slime around.
        if (Vector2.Dot(finalDirection, desiredDirection) < 0.2f)
        {
            finalDirection = desiredDirection;
        }

        Vector2 newPosition = rb.position + finalDirection * (CurrentSpeed * Time.fixedDeltaTime);
        if (!navigationProvider.IsWalkable(newPosition, selfCollider, navigationProbeRadius))
        {
            StopMoving();
            return;
        }

        rb.MovePosition(newPosition);
    }

    private Vector2 CheckIfStuck()
    {
        Collider2D obstacle = Physics2D.OverlapCircle(rb.position, 0.3f, obstacleLayer);
        if (obstacle == null)
        {
            return Vector2.zero;
        }

        Vector2 closestPoint = obstacle.ClosestPoint(rb.position);
        if (Vector2.Distance(closestPoint, rb.position) < 0.01f)
        {
            return (rb.position - (Vector2)obstacle.bounds.center).normalized;
        }

        return (rb.position - closestPoint).normalized;
    }

    private Vector2 CalculateObstacleAvoidance(Vector2 desiredDirection)
    {
        Vector2 avoidance = Vector2.zero;
        Vector2 currentPos = rb.position;
        float spreadAngle = 90f;
        float angleStep = spreadAngle / Mathf.Max(rayCount - 1, 1);
        float startAngle = -spreadAngle / 2f;
        float desiredAngle = Mathf.Atan2(desiredDirection.y, desiredDirection.x) * Mathf.Rad2Deg;
        int obstaclesDetected = 0;

        for (int i = 0; i < rayCount; i++)
        {
            float currentAngle = desiredAngle + startAngle + (angleStep * i);
            float rad = currentAngle * Mathf.Deg2Rad;
            Vector2 rayDirection = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            RaycastHit2D hit = Physics2D.Raycast(currentPos, rayDirection, obstacleDetectionDistance, obstacleLayer);

            if (hit.collider == null)
            {
                continue;
            }

            obstaclesDetected++;
            Vector2 awayFromObstacle = (currentPos - hit.point).normalized;
            float distance = Mathf.Max(hit.distance, 0.01f);
            float weight = Mathf.Pow(1f - (distance / obstacleDetectionDistance), 2f);
            weight = Mathf.Clamp(weight, 0.5f, 3f);

            avoidance += awayFromObstacle * weight * avoidanceForce;
            Vector2 perpendicular = new Vector2(-rayDirection.y, rayDirection.x);
            avoidance += perpendicular * weight * avoidanceForce * 0.5f;
        }

        if (obstaclesDetected > 0)
        {
            avoidance *= 1f + (obstaclesDetected * 0.3f);
        }

        return avoidance;
    }

    private Vector2 AdjustAvoidance(Vector2 desiredDirection, Vector2 avoidance)
    {
        if (avoidance.sqrMagnitude <= 0.0001f)
        {
            return Vector2.zero;
        }

        Vector2 avoidanceDirection = avoidance.normalized;
        float oppositeDot = Vector2.Dot(avoidanceDirection, desiredDirection);
        if (oppositeDot < -0.25f)
        {
            avoidance *= 0.2f;
        }

        return Vector2.ClampMagnitude(avoidance, avoidanceForce);
    }

    public void MoveTo(Vector2 targetPosition, float speed)
    {
        TargetPosition = targetPosition;
        speedMultiplier = Mathf.Max(0f, speed);
        HasTarget = true;
    }

    public void StopMoving()
    {
        HasTarget = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (HasTarget)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(TargetPosition, 0.2f);
            Gizmos.DrawLine(transform.position, TargetPosition);
        }

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, obstacleDetectionDistance);
    }
}
