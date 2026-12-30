using UnityEngine;

/// <summary>Passes the slime's state to its animator.</summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SlimeAI))]
[RequireComponent(typeof(EnemyHealth))]
public class SlimeForestAnimatorDriver : MonoBehaviour
{
    private static readonly int SpeedParameter = Animator.StringToHash("Speed");
    private static readonly int FacingXParameter = Animator.StringToHash("FacingX");
    private static readonly int FacingYParameter = Animator.StringToHash("FacingY");
    private static readonly int AttackParameter = Animator.StringToHash("Attack");
    private static readonly int HurtParameter = Animator.StringToHash("Hurt");
    private static readonly int DeadParameter = Animator.StringToHash("Dead");

    private Animator animator;
    private SlimeAI slimeAI;
    private EnemyDeathNotifier deathNotifier;
    private EnemyHealth health;
    private bool isDead;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        slimeAI = GetComponent<SlimeAI>();
        deathNotifier = GetComponent<EnemyDeathNotifier>();
        health = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        deathNotifier.Died += OnDied;
        health.Damaged += OnDamaged;
    }

    private void OnDisable()
    {
        deathNotifier.Died -= OnDied;
        health.Damaged -= OnDamaged;
    }

    private void Update()
    {
        animator.SetFloat(SpeedParameter, slimeAI.AnimationSpeed);
        animator.SetFloat(FacingXParameter, slimeAI.FacingDirection.x);
        animator.SetFloat(FacingYParameter, slimeAI.FacingDirection.y);
    }

    public void TriggerAttack()
    {
        if (!isDead)
        {
            animator.ResetTrigger(HurtParameter);
            animator.SetTrigger(AttackParameter);
        }
    }

    private void OnDamaged()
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
}
