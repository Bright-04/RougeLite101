using UnityEngine;

/// <summary>Passes the slime's state to its animator.</summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SlimeAI))]
[RequireComponent(typeof(EnemyDeathNotifier))]
public class SlimeForestAnimatorDriver : MonoBehaviour
{
    private static readonly int SpeedParameter = Animator.StringToHash("Speed");
    private static readonly int FacingParameter = Animator.StringToHash("Facing");
    private static readonly int AttackParameter = Animator.StringToHash("Attack");
    private static readonly int HurtParameter = Animator.StringToHash("Hurt");
    private static readonly int DeadParameter = Animator.StringToHash("Dead");

    private Animator animator;
    private SlimeAI slimeAI;
    private EnemyDeathNotifier deathNotifier;
    private Flash flash;
    private bool isDead;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        slimeAI = GetComponent<SlimeAI>();
        deathNotifier = GetComponent<EnemyDeathNotifier>();
        flash = GetComponent<Flash>();
    }

    private void OnEnable()
    {
        deathNotifier.Died += OnDied;
        if (flash != null)
        {
            flash.StartedFlashing += OnStartedFlashing;
        }
    }

    private void OnDisable()
    {
        deathNotifier.Died -= OnDied;
        if (flash != null)
        {
            flash.StartedFlashing -= OnStartedFlashing;
        }
    }

    private void Update()
    {
        animator.SetFloat(SpeedParameter, slimeAI.AnimationSpeed);
        animator.SetInteger(FacingParameter, ToFacingIndex(slimeAI.FacingDirection));
    }

    public void TriggerAttack()
    {
        if (!isDead)
        {
            animator.ResetTrigger(HurtParameter);
            animator.SetTrigger(AttackParameter);
        }
    }

    private void OnStartedFlashing()
    {
        if (!isDead)
        {
            animator.ResetTrigger(AttackParameter);
            animator.SetTrigger(HurtParameter);
        }
    }

    private void OnDied(EnemyDeathNotifier _)
    {
        isDead = true;
        animator.ResetTrigger(AttackParameter);
        animator.ResetTrigger(HurtParameter);
        animator.SetBool(DeadParameter, true);
    }

    // The numbers match the animator: 0 down, 1 left, 2 right, 3 up.
    private static int ToFacingIndex(Vector2 facing)
    {
        if (facing.x != 0f)
        {
            return facing.x < 0f ? 1 : 2;
        }

        return facing.y > 0f ? 3 : 0;
    }
}
