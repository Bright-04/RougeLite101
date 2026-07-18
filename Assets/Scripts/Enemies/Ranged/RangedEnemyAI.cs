using System.Collections;
using UnityEngine;

/// <summary>
/// Rests, walks a bit, then attacks if it has noticed the player. Used by skeletons and tribals.
/// The EnemyAttack on the same object decides what the attack does.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyAttack))]
public class RangedEnemyAI : MonoBehaviour, IEnemyBehaviour, IDdaAdaptiveEnemy
{
    private static readonly int IsMovingParameter = Animator.StringToHash("IsMoving");
    private static readonly int AttackParameter = Animator.StringToHash("Attack");
    private static readonly int FinishedParameter = Animator.StringToHash("Finished");

    [SerializeField] private float detectRange = 6f;
    [SerializeField] private float idleTime = 1f;
    [SerializeField] private float walkTime = 2f;
    [SerializeField] private float moveSpeed = 2f;
    [Tooltip("Walks towards the player after noticing them. Otherwise walks in random directions.")]
    [SerializeField] private bool approachesPlayer;
    [Tooltip("Optional second animator, such as a bow, that plays the same states as the body.")]
    [SerializeField] private Animator weaponAnimator;

    private Rigidbody2D body;
    private Animator bodyAnimator;
    private SpriteRenderer spriteRenderer;
    private EnemyAttack attack;
    private Vector2 walkDirection;
    private bool hasNoticedPlayer;

    // The adaptive difficulty makes the whole routine faster or slower.
    private float pace = 1f;

    public Transform Target { get; private set; }
    public bool IsAttacking { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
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
    }

    private void FixedUpdate()
    {
        if (walkDirection != Vector2.zero)
        {
            body.MovePosition(body.position + walkDirection * (moveSpeed * pace * Time.fixedDeltaTime));
        }
    }

    private IEnumerator Behave()
    {
        while (true)
        {
            yield return new WaitForSeconds(idleTime / pace);

            StartWalking();
            yield return new WaitForSeconds(walkTime / pace);
            StopWalking();

            if (hasNoticedPlayer && Target != null)
            {
                yield return Attack();
                yield return new WaitForSeconds(attack.Cooldown / pace);
            }
        }
    }

    private void StartWalking()
    {
        walkDirection = approachesPlayer && hasNoticedPlayer && Target != null
            ? ((Vector2)(Target.position - transform.position)).normalized
            : Random.insideUnitCircle.normalized;
        SetMoving(true);
    }

    private void StopWalking()
    {
        walkDirection = Vector2.zero;
        body.linearVelocity = Vector2.zero;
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
