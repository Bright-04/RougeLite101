using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Walks after the player, jumps on them, and throws a ring of slime.</summary>
[RequireComponent(typeof(EnemyMover))]
[RequireComponent(typeof(Rigidbody2D))]
public class SlimeKingAI : BossAI
{
    private static readonly int IsMovingParameter = Animator.StringToHash("IsMoving");
    private static readonly int JumpParameter = Animator.StringToHash("Jump");
    private static readonly int LandParameter = Animator.StringToHash("Land");
    private static readonly int ShakeParameter = Animator.StringToHash("Shake");

    private const float LandingShake = 0.2f;
    private const float LandingSquash = 0.25f;

    [Header("Jump")]
    [SerializeField] private float jumpChargeDuration = 0.6f;
    [Tooltip("How long the shadow follows the player.")]
    [SerializeField] private float shadowFollowDuration = 1f;
    [Tooltip("How long the shadow stands still before the landing. In this time the player can escape.")]
    [SerializeField] private float shadowStayDuration = 0.5f;
    [SerializeField] private float landingDuration = 0.6f;
    [Tooltip("Half the width of the area in which the landing hurts.")]
    [SerializeField] private float jumpImpactRadius = 2.5f;
    [SerializeField] private float jumpDamage = 30f;
    [SerializeField] private float jumpKnockbackForce = 15f;
    [SerializeField] private LandingMark landingMarkPrefab;
    [SerializeField] private float jumpCooldown = 5f;

    [Header("Ring of slime")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private int projectileCount = 8;
    [SerializeField] private float projectileRadius = 2.2f;
    [SerializeField] private float shakeDuration = 0.6f;
    [Tooltip("How long the ring waits before it flies at the player.")]
    [SerializeField] private float delayBeforeLaunch = 1.5f;
    [SerializeField] private float shakeCooldown = 5f;

    private readonly List<EnemyProjectile> ring = new List<EnemyProjectile>();

    private EnemyMover mover;
    private Rigidbody2D body;
    private Renderer[] pictures;

    protected override void Awake()
    {
        base.Awake();
        mover = GetComponent<EnemyMover>();
        body = GetComponent<Rigidbody2D>();
        pictures = GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        bool isWalking = !IsAttacking && HasPlayer;
        if (isWalking)
        {
            mover.MoveTo(PlayerCenter);
        }
        else
        {
            mover.Stop();
        }

        Animator.SetBool(IsMovingParameter, isWalking);
    }

    // Also runs on death, which disables every enemy behaviour.
    private void OnDisable()
    {
        foreach (EnemyProjectile projectile in ring)
        {
            if (projectile != null)
            {
                Destroy(projectile.gameObject);
            }
        }
    }

    protected override BossAttack[] CreateAttacks()
    {
        return new[] { new BossAttack(Jump, jumpCooldown), new BossAttack(ThrowRing, shakeCooldown) };
    }

    private IEnumerator Jump()
    {
        Health.SetInvulnerable(true);
        Animator.SetTrigger(JumpParameter);
        yield return new WaitForSeconds(jumpChargeDuration);

        SetInAir(true);
        LandingMark mark = Instantiate(landingMarkPrefab);
        mark.Follow(jumpImpactRadius * 2f, BodyRadius);
        yield return new WaitForSeconds(shadowFollowDuration);
        mark.Lock();
        yield return new WaitForSeconds(shadowStayDuration);

        PlaceAt(mark.transform.position);
        SetInAir(false);
        Animator.SetTrigger(LandParameter);
        AudioPlayer.Play(Sound.BossSlam);
        CameraFollow.Shake(LandingShake);
        BodyPicture.Of(this).Squash(LandingSquash);
        if (HasPlayer && mark.Covers(PlayerCenter, PlayerMovement.Instance.Body.bounds.extents.x))
        {
            EnemyDamage.Hit(PlayerMovement.Instance.gameObject, jumpDamage, true, transform, jumpKnockbackForce);
        }

        Destroy(mark.gameObject);
        Health.SetInvulnerable(false);
        yield return new WaitForSeconds(landingDuration);
    }

    // High above the room nothing can see or touch the king.
    private void SetInAir(bool isInAir)
    {
        body.simulated = !isInAir;
        foreach (Renderer picture in pictures)
        {
            picture.enabled = !isInAir;
        }
    }

    private IEnumerator ThrowRing()
    {
        Animator.SetTrigger(ShakeParameter);
        yield return new WaitForSeconds(shakeDuration);

        ring.Clear();
        for (int i = 0; i < projectileCount; i++)
        {
            Vector2 offset = Quaternion.Euler(0f, 0f, i * 360f / projectileCount) * Vector2.right * projectileRadius;
            ring.Add(Instantiate(projectilePrefab, Walls.LastFreePoint(Center, Center + offset), Quaternion.identity));
        }

        yield return new WaitForSeconds(delayBeforeLaunch);
        if (!HasPlayer)
        {
            yield break;
        }

        Vector2 target = PlayerCenter;
        foreach (EnemyProjectile projectile in ring)
        {
            if (projectile != null)
            {
                projectile.Launch(target - (Vector2)projectile.transform.position);
            }
        }
    }
}
