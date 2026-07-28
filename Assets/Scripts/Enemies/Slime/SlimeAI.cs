using UnityEngine;

/// <summary>
/// Wanders until it notices the player, then chases and attacks up close.
/// SlimeSenses knows about the player, SlimeMovement about walking and facing.
/// </summary>
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SlimePathFinding))]
public class SlimeAI : MonoBehaviour, IEnemyBehaviour, IDdaAdaptiveEnemy
{
    private enum State
    {
        Idle,
        Wander,
        Alert,
        Chase,
        Attack,
        Recover,
        Hurt
    }

    // The hit area is active from this part of the commit phase until its end.
    private const float HitStart = 0.35f;

    [SerializeField] private SlimeBehaviorProfile behaviorProfile = new SlimeBehaviorProfile();
    [SerializeField] private LayerMask playerLayer;

    private Collider2D body;
    private SlimeSenses senses;
    private SlimeMovement movement;
    private SlimeForestAnimatorDriver animatorDriver;
    private Flash flash;

    private State state;
    private float stateStartTime;
    private float stateEndTime;
    private float nextIdleTurnTime;
    private float nextAttackTime;
    private bool isClosingIn;
    private bool hasHit;

    // The adaptive difficulty makes the slime notice, chase and attack faster or slower.
    private float pace = 1f;

    public Vector2 FacingDirection => movement.Facing;

    /// <summary>Walking speed for the animation. 0 while standing, also when waiting for the next attack.</summary>
    public float AnimationSpeed
    {
        get
        {
            bool isWalking = state == State.Wander ||
                (state == State.Chase && senses.GapToPlayer > behaviorProfile.attackRange);
            return isWalking ? movement.Speed : 0f;
        }
    }

    private void Awake()
    {
        body = GetComponent<Collider2D>();
        DungeonNavigationProvider navigation = DungeonNavigationProvider.FindOrCreate();
        senses = new SlimeSenses(behaviorProfile, navigation, body);
        movement = new SlimeMovement(behaviorProfile, navigation, GetComponent<SlimePathFinding>(), GetComponent<Rigidbody2D>());
        animatorDriver = GetComponent<SlimeForestAnimatorDriver>();
        flash = GetComponent<Flash>();
    }

    private void OnValidate()
    {
        behaviorProfile.Validate();
    }

    private void OnEnable()
    {
        if (flash != null)
        {
            flash.StartedFlashing += EnterHurt;
        }
    }

    // Also runs on death, which disables every enemy behaviour.
    private void OnDisable()
    {
        if (flash != null)
        {
            flash.StartedFlashing -= EnterHurt;
        }

        EnterIdle();
    }

    private void Start()
    {
        if (!movement.TryLeaveWall())
        {
            enabled = false;
            return;
        }

        EnterIdle();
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
        switch (state)
        {
            case State.Idle:
                UpdateIdle();
                break;
            case State.Wander:
                UpdateWander();
                break;
            case State.Alert:
                FacePlayer();
                ChaseOrRestWhenTimeIsUp();
                break;
            case State.Chase:
                UpdateChase();
                break;
            case State.Attack:
                UpdateAttack();
                break;
            case State.Recover:
            case State.Hurt:
                ChaseOrRestWhenTimeIsUp();
                break;
        }
    }

    private void UpdateIdle()
    {
        if (senses.NoticesPlayer(pace))
        {
            EnterAlert();
            return;
        }

        if (Time.time >= nextIdleTurnTime)
        {
            ScheduleIdleTurn();
            movement.TurnTo(Random.insideUnitCircle);
        }

        if (IsStateTimeUp)
        {
            EnterWander();
        }
    }

    private void UpdateWander()
    {
        if (senses.NoticesPlayer(pace))
        {
            EnterAlert();
            return;
        }

        movement.LookWhereItGoes();
        if (IsStateTimeUp || !movement.HasTarget)
        {
            EnterIdle();
        }
    }

    private void UpdateChase()
    {
        if (!senses.IsPlayerInReach)
        {
            EnterIdle();
            return;
        }

        float gap = senses.GapToPlayer;
        if (gap <= behaviorProfile.attackRange)
        {
            isClosingIn = true;
            movement.Stop();
            FacePlayer();
            if (Time.time >= nextAttackTime)
            {
                EnterAttack();
            }

            return;
        }

        // Slowing down starts closer than it ends, so the speed does not flicker at the edge.
        float closeRange = behaviorProfile.attackExitRange + (isClosingIn ? behaviorProfile.meleeHoldExitBuffer : 0f);
        isClosingIn = gap <= closeRange;

        movement.Follow(senses.PlayerPosition, isClosingIn
            ? behaviorProfile.meleeHoldSpeedMultiplier
            : behaviorProfile.chaseSpeedMultiplier * pace);
        movement.LookWhereItGoes();
    }

    private void UpdateAttack()
    {
        FacePlayer();

        float hitTime = stateStartTime + behaviorProfile.attackWindupDuration + behaviorProfile.attackCommitDuration * HitStart;
        if (!hasHit && Time.time >= hitTime)
        {
            hasHit = TryHitPlayer();
        }

        if (IsStateTimeUp || senses.GapToPlayer > behaviorProfile.attackExitRange)
        {
            EnterState(State.Recover, behaviorProfile.recoverDuration / pace);
        }
    }

    private void ChaseOrRestWhenTimeIsUp()
    {
        if (!IsStateTimeUp)
        {
            return;
        }

        if (senses.IsPlayerInReach)
        {
            EnterChase();
        }
        else
        {
            EnterIdle();
        }
    }

    private void EnterIdle()
    {
        EnterState(State.Idle, Random.Range(behaviorProfile.idleDurationMin, behaviorProfile.idleDurationMax));
        ScheduleIdleTurn();
    }

    private void EnterWander()
    {
        EnterState(State.Wander, Random.Range(behaviorProfile.wanderDurationMin, behaviorProfile.wanderDurationMax));
        movement.WanderNearby();
    }

    private void EnterAlert()
    {
        EnterState(State.Alert, Random.Range(behaviorProfile.reactionDelayMin, behaviorProfile.reactionDelayMax));
    }

    private void EnterChase()
    {
        EnterState(State.Chase, 0f);
        isClosingIn = false;
    }

    private void EnterAttack()
    {
        float attackDuration = behaviorProfile.attackWindupDuration + behaviorProfile.attackCommitDuration;
        EnterState(State.Attack, attackDuration);
        hasHit = false;
        nextAttackTime = Time.time + attackDuration + (behaviorProfile.recoverDuration + behaviorProfile.attackCooldown) / pace;

        if (animatorDriver != null)
        {
            animatorDriver.TriggerAttack();
        }
    }

    private void EnterHurt()
    {
        EnterState(State.Hurt, behaviorProfile.hurtDuration);
    }

    // Every state starts standing still. Wander and chase choose where to go afterwards.
    private void EnterState(State newState, float duration)
    {
        state = newState;
        stateStartTime = Time.time;
        stateEndTime = Time.time + duration;
        movement.Stop();
    }

    private bool IsStateTimeUp => Time.time >= stateEndTime;

    private void ScheduleIdleTurn()
    {
        nextIdleTurnTime = Time.time + Random.Range(behaviorProfile.minThinkInterval, behaviorProfile.maxThinkInterval);
    }

    private void FacePlayer()
    {
        if (senses.Player != null)
        {
            movement.TurnAtOnce(senses.PlayerPosition - (Vector2)body.bounds.center);
        }
    }

    private bool TryHitPlayer()
    {
        bool isPlayerInHitArea = senses.Player != null &&
            Physics2D.OverlapCircle(GetAttackPoint(body.bounds.center, movement.Facing), behaviorProfile.attackHitRadius, playerLayer) != null;

        return isPlayerInHitArea && senses.HasClearLineToPlayer() &&
            EnemyDamage.Hit(senses.Player, behaviorProfile.attackDamage, false, transform, behaviorProfile.attackKnockbackForce);
    }

    private Vector2 GetAttackPoint(Vector2 bodyCenter, Vector2 facing)
    {
        Vector2 side = new Vector2(-facing.y, facing.x);
        Vector2 offset = behaviorProfile.attackHitOffset;
        return bodyCenter + side * offset.x + facing * offset.y;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, behaviorProfile.detectionRange * pace);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, behaviorProfile.loseInterestRange);

        Vector2 facing = movement != null ? movement.Facing : Vector2.down;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetAttackPoint(GetComponent<Collider2D>().bounds.center, facing), behaviorProfile.attackHitRadius);
    }
}
