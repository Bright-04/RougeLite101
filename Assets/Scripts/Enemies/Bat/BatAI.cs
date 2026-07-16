using System.Collections;
using UnityEngine;

public enum BatAIState
{
    Idle,
    Repositioning,
    Aiming,
    Firing,
    Recovering,
    Dead
}

public class BatAI : MonoBehaviour, IEnemyBehaviour, IDdaAdaptiveEnemy
{
    private const float ThinkInterval = 0.05f;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 8f;

    [Header("Ranged Attack")]
    [SerializeField] private float preferredAttackRange = 5f;
    [SerializeField] private float minimumDistanceFromPlayer = 2.5f;
    [SerializeField] private float repositionSpeed = 3.5f;
    [SerializeField] private float shootCooldown = 1.5f;
    [SerializeField] private float aimWindupTime = 0.45f;
    [SerializeField] private float postShotRecoveryTime = 0.5f;
    [SerializeField] private float projectileSpeed = 6f;
    [SerializeField] private float projectileSpawnOffset = 0.9f;
    [SerializeField] private EnemyProjectile fireballProjectilePrefab;
    [SerializeField] private Transform firePoint;

    [Header("Visual Effects")]
    [SerializeField] private float prepareFlashSpeed = 10f;
    [SerializeField] private Color prepareColor = new Color(1f, 0.3f, 0.3f, 1f);

    [Header("Roaming")]
    [SerializeField] private float roamRadius = 2f;
    [SerializeField] private float roamSpeed = 1.5f;

    private BatAIState state;
    private BatPathFinding batPathFinding;
    private Transform playerTransform;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Vector3 originalScale;
    private Vector2 roamCenter;
    private float roamAngle;
    private float nextShootTime;

    // The adaptive difficulty makes bats notice, move, aim and shoot faster or slower.
    private float pace = 1f;

    private float DetectionRange => detectionRange * pace;

    private void Awake()
    {
        batPathFinding = GetComponent<BatPathFinding>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        state = BatAIState.Idle;
    }

    private void Start()
    {
        TryFindPlayer();

        roamCenter = transform.position;
        roamAngle = Random.Range(0f, 360f);

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        originalScale = transform.localScale;
        StartCoroutine(AIBehaviour());
    }

    private IEnumerator AIBehaviour()
    {
        while (state != BatAIState.Dead)
        {
            if (playerTransform == null)
            {
                TryFindPlayer();
                HandleIdleRoaming();
                yield return new WaitForSeconds(0.5f);
                continue;
            }

            float distance = Vector2.Distance(transform.position, playerTransform.position);

            if (distance > DetectionRange)
            {
                state = BatAIState.Idle;
                RestoreVisuals();
                HandleIdleRoaming();
                yield return new WaitForSeconds(ThinkInterval);
                continue;
            }

            if (ShouldReposition(distance))
            {
                state = BatAIState.Repositioning;
                RestoreVisuals();
                Reposition(distance);
                yield return new WaitForSeconds(ThinkInterval);
                continue;
            }

            if (Time.time >= nextShootTime)
            {
                yield return AimAndFire();
                continue;
            }

            state = BatAIState.Recovering;
            RestoreVisuals();
            batPathFinding?.StopMoving();
            yield return new WaitForSeconds(ThinkInterval);
        }
    }

    private void HandleIdleRoaming()
    {
        if (batPathFinding == null)
        {
            return;
        }

        roamAngle += roamSpeed * ThinkInterval * 50f;
        if (roamAngle > 360f)
        {
            roamAngle -= 360f;
        }

        float rad = roamAngle * Mathf.Deg2Rad;
        Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * roamRadius;
        batPathFinding.SetMoveSpeed(repositionSpeed * pace);
        batPathFinding.MoveTo(roamCenter + offset);
    }

    private bool ShouldReposition(float distance)
    {
        return distance > preferredAttackRange + 0.35f ||
               distance < minimumDistanceFromPlayer;
    }

    private void Reposition(float distance)
    {
        if (batPathFinding == null || playerTransform == null)
        {
            return;
        }

        Vector2 batPosition = transform.position;
        Vector2 playerPosition = playerTransform.position;
        Vector2 fromPlayer = (batPosition - playerPosition).normalized;

        if (fromPlayer == Vector2.zero)
        {
            fromPlayer = Random.insideUnitCircle.normalized;
        }

        Vector2 targetPosition = distance < minimumDistanceFromPlayer
            ? batPosition + fromPlayer * minimumDistanceFromPlayer
            : playerPosition + fromPlayer * preferredAttackRange;

        batPathFinding.SetMoveSpeed(repositionSpeed * pace);
        batPathFinding.MoveTo(targetPosition);
        FacePlayer();
    }

    private IEnumerator AimAndFire()
    {
        state = BatAIState.Aiming;
        batPathFinding?.StopMoving();

        float timer = aimWindupTime / pace;
        while (timer > 0f && playerTransform != null)
        {
            FacePlayer();
            ShowAimingVisual();
            timer -= ThinkInterval;
            yield return new WaitForSeconds(ThinkInterval);
        }

        state = BatAIState.Firing;
        FireProjectile();
        RestoreVisuals();

        state = BatAIState.Recovering;
        nextShootTime = Time.time + (shootCooldown + postShotRecoveryTime) / pace;
        yield return new WaitForSeconds(postShotRecoveryTime / pace);
    }

    private void FireProjectile()
    {
        if (playerTransform == null)
        {
            return;
        }

        Vector2 aimOrigin = firePoint != null ? firePoint.position : transform.position;
        Vector2 direction = ((Vector2)playerTransform.position - aimOrigin).normalized;
        if (direction == Vector2.zero)
        {
            direction = Vector2.right;
        }

        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : (Vector3)(aimOrigin + direction * projectileSpawnOffset);

        Instantiate(fireballProjectilePrefab, spawnPosition, Quaternion.identity).Launch(direction, projectileSpeed * pace);
    }

    private void TryFindPlayer()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    private void FacePlayer()
    {
        if (playerTransform == null)
        {
            return;
        }

        Vector3 scale = originalScale;
        scale.x = Mathf.Abs(scale.x) * (playerTransform.position.x < transform.position.x ? -1f : 1f);
        transform.localScale = scale;
    }

    private void ShowAimingVisual()
    {
        if (spriteRenderer != null)
        {
            float flashValue = Mathf.PingPong(Time.time * prepareFlashSpeed, 1f);
            spriteRenderer.color = Color.Lerp(originalColor, prepareColor, flashValue);
        }
    }

    private void RestoreVisuals()
    {
        if (spriteRenderer != null && spriteRenderer.color != originalColor)
        {
            spriteRenderer.color = originalColor;
        }
    }

    public void InitializeDda(DdaRuntimeModifiers modifiers)
    {
        if (modifiers != null)
        {
            pace = modifiers.SpeedMultiplier;
        }
    }

    private void OnDisable()
    {
        state = BatAIState.Dead;
        batPathFinding?.StopMoving();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, DetectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, preferredAttackRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, minimumDistanceFromPlayer);
    }
}
