using System.Collections;
using UnityEngine;

/// <summary>
/// Rests, walks a bit, then attacks if it has noticed the player. Used by skeletons and tribals.
/// The EnemyAttack on the same object decides what the attack does.
/// </summary>
[RequireComponent(typeof(EnemyMover))]
[RequireComponent(typeof(EnemyAttack))]
public class RangedEnemyAI : MonoBehaviour, IEnemyBehaviour, IDdaAdaptiveEnemy
{
    private static readonly int IsMovingParameter = Animator.StringToHash("IsMoving");
    private static readonly int AttackParameter = Animator.StringToHash("Attack");
    private static readonly int FinishedParameter = Animator.StringToHash("Finished");

    // Closer than this it would push the player around.
    private const float DistanceToPlayer = 3f;

    [SerializeField] private float detectRange = 6f;
    [SerializeField] private float idleTime = 1f;
    [SerializeField] private float walkTime = 2f;
    [Tooltip("Walks towards the player after noticing them. Otherwise walks in random directions.")]
    [SerializeField] private bool approachesPlayer;
    [Tooltip("Optional second animator, such as a bow, that plays the same states as the body.")]
    [SerializeField] private Animator weaponAnimator;

    private EnemyMover mover;
    private Animator bodyAnimator;
    private SpriteRenderer spriteRenderer;
    private EnemyAttack attack;
    private bool isFollowingPlayer;
    private bool hasNoticedPlayer;

    // The adaptive difficulty makes the whole routine faster or slower.
    private float pace = 1f;

    public Transform Target { get; private set; }
    public bool IsAttacking { get; private set; }

    private void Awake()
    {
        mover = GetComponent<EnemyMover>();
        bodyAnimator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        attack = GetComponent<EnemyAttack>();
    }

    private void Start()
    {
        if (PlayerMovement.Instance != null)
        {
            Target = PlayerMovement.Instance.transform;
        }

        StartCoroutine(Behave());
    }

    public void InitializeDda(DdaRuntimeModifiers modifiers)
    {
        if (modifiers != null)
        {
            pace = modifiers.SpeedMultiplier;
        }
    }

    private void Update()
    {
        if (Target == null)
        {
            return;
        }

        if (Vector2.Distance(transform.position, Target.position) <= detectRange * pace)
        {
            hasNoticedPlayer = true;
        }

        if (hasNoticedPlayer)
        {
            spriteRenderer.flipX = Target.position.x < transform.position.x;
        }

        if (isFollowingPlayer)
        {
            FollowPlayer();
        }
    }

    private void OnDisable()
    {
        isFollowingPlayer = false;
        mover.Stop();
    }

    private IEnumerator Behave()
    {
        while (true)
        {
            yield return new WaitForSeconds(idleTime / pace);

            StartWalking();
            yield return new WaitForSeconds(walkTime / pace);
            StopWalking();

            if (hasNoticedPlayer && Target != null && CanHitPlayer())
            {
                yield return Attack();
                yield return new WaitForSeconds(attack.Cooldown / pace);
            }
        }
    }

    private void StartWalking()
    {
        isFollowingPlayer = hasNoticedPlayer && Target != null && (approachesPlayer || !CanHitPlayer());
        if (!isFollowingPlayer &&
            FloorNavigation.TryGetPlaceNear(mover.Center, mover.Speed * walkTime, mover.BodyRadius, out Vector2 place))
        {
            mover.MoveTo(place, pace);
        }

        SetMoving(true);
    }

    private void FollowPlayer()
    {
        Vector2 player = PlayerMovement.Instance.Body.bounds.center;
        if (Vector2.Distance(mover.Center, player) <= DistanceToPlayer && CanHitPlayer())
        {
            mover.Stop();
        }
        else
        {
            mover.MoveTo(player, pace);
        }
    }

    private bool CanHitPlayer()
    {
        return !attack.NeedsClearLine || FloorNavigation.HasClearLine(mover.Center, PlayerMovement.Instance.Body.bounds.center);
    }

    private void StopWalking()
    {
        isFollowingPlayer = false;
        mover.Stop();
        SetMoving(false);
    }

    private IEnumerator Attack()
    {
        IsAttacking = true;
        Trigger(AttackParameter);
        yield return new WaitForSeconds(attack.WindUp);

        if (Target != null)
        {
            yield return attack.Perform(Target);
        }

        Trigger(FinishedParameter);
        IsAttacking = false;
    }

    private void SetMoving(bool isMoving)
    {
        bodyAnimator.SetBool(IsMovingParameter, isMoving);
        if (weaponAnimator != null)
        {
            weaponAnimator.SetBool(IsMovingParameter, isMoving);
        }
    }

    private void Trigger(int parameter)
    {
        bodyAnimator.SetTrigger(parameter);
        if (weaponAnimator != null)
        {
            weaponAnimator.SetTrigger(parameter);
        }
    }
}
