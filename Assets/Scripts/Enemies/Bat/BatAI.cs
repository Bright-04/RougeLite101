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

/// <summary>Circles until it notices the player, then keeps its distance and spits fire.</summary>
[RequireComponent(typeof(EnemyMover))]
public class BatAI : MonoBehaviour, IEnemyBehaviour, IDdaAdaptiveEnemy
{
    private const float ThinkInterval = 0.05f;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 8f;

    [Header("Ranged Attack")]
    [SerializeField] private float preferredAttackRange = 5f;
    [SerializeField] private float minimumDistanceFromPlayer = 2.5f;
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
    private EnemyMover mover;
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
        mover = GetComponent<EnemyMover>();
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

            if (ShouldReposition(distance) || !HasClearShot())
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
            mover.Stop();
            yield return new WaitForSeconds(ThinkInterval);
        }
    }

    private void HandleIdleRoaming()
    {
        roamAngle += roamSpeed * ThinkInterval * 50f;
        if (roamAngle > 360f)
        {
            roamAngle -= 360f;
        }

        float rad = roamAngle * Mathf.Deg2Rad;
        Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * roamRadius;
        FlyStraightTo(roamCenter + offset);
    }

    private bool ShouldReposition(float distance)
    {
        return distance > preferredAttackRange + 0.35f ||
               distance < minimumDistanceFromPlayer;
    }

    private void Reposition(float distance)
    {
        Vector2 batPosition = transform.position;
        Vector2 playerPosition = playerTransform.position;
        Vector2 fromPlayer = (batPosition - playerPosition).normalized;

        if (fromPlayer == Vector2.zero)
        {
            fromPlayer = Random.insideUnitCircle.normalized;
        }

        if (!HasClearShot())
        {
            mover.MoveTo(playerPosition, pace);
        }
        else if (distance < minimumDistanceFromPlayer)
        {
            FlyStraightTo(batPosition + fromPlayer * minimumDistanceFromPlayer);
        }
        else
        {
            mover.MoveTo(playerPosition + fromPlayer * preferredAttackRange, pace);
        }

        FacePlayer();
    }

    private bool HasClearShot()
    {
        return FloorNavigation.HasClearLine(mover.Center, playerTransform.position);
    }

    // Stops at walls. Without this, the mover would look for a way around them.
    private void FlyStraightTo(Vector2 target)
    {
        if (FloorNavigation.HasClearLine(mover.Center, target, mover.BodyRadius))
        {
            mover.MoveTo(target, pace);
        }
        else
        {
            mover.Stop();
        }
    }

    private IEnumerator AimAndFire()
    {
        state = BatAIState.Aiming;
        mover.Stop();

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

        Instantiate(fireballProjectilePrefab, Walls.LastFreePoint(mover.Center, spawnPosition), Quaternion.identity)
            .Launch(direction, projectileSpeed * pace);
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
        mover.Stop();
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
