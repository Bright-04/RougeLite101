using RougeLite.Combat.Damage;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Health, hit reaction, rewards and death for every enemy.
/// Values that differ between enemies are set on their prefabs.
/// </summary>
[RequireComponent(typeof(EnemyDeathNotifier))]
[RequireComponent(typeof(EnemyDeathAnimation))]
public class EnemyHealth : MonoBehaviour, IDamageable, IDdaAdaptiveEnemy
{
    [FormerlySerializedAs("startingHealth")]
    [SerializeField, Min(1)] private int maxHealth = 20;
    [SerializeField] private float hitKnockbackForce = 15f;

    [Header("Rewards")]
    [SerializeField] private int goldReward = 10;
    [SerializeField] private float expReward = 5f;

    [Header("Optional")]
    [SerializeField] private EnemyHealthBar healthBar;

    private Knockback knockback;
    private Flash flash;
    private bool isDdaApplied;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    private void Awake()
    {
        knockback = GetComponent<Knockback>();
        flash = GetComponent<Flash>();
        CurrentHealth = maxHealth;
    }

    // Runs after InitializeDda, so the bar starts with the final health.
    private void Start()
    {
        ShowHealthBar();
    }

    public void InitializeDda(DdaRuntimeModifiers modifiers)
    {
        if (isDdaApplied || modifiers == null)
        {
            return;
        }

        isDdaApplied = true;
        maxHealth = Mathf.Max(1, Mathf.RoundToInt(maxHealth * LimitHealthMultiplier(modifiers.HealthMultiplier)));
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead || !CanTakeDamage)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        UpdateHealthBar();

        if (CurrentHealth == 0)
        {
            Die();
            return;
        }

        ReactToHit();
    }

    protected virtual bool CanTakeDamage => true;

    protected virtual float LimitHealthMultiplier(float multiplier) => multiplier;

    protected virtual void ShowHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.Initialize(transform, maxHealth);
        }
    }

    protected virtual void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.UpdateHealth(CurrentHealth);
        }
    }

    protected virtual void HideHealthBar()
    {
    }

    private void ReactToHit()
    {
        if (knockback != null && PlayerMovement.Instance != null)
        {
            knockback.GetKnockedBack(PlayerMovement.Instance.transform, hitKnockbackForce);
        }

        if (flash != null)
        {
            StartCoroutine(flash.FlashRoutine());
        }
    }

    private void Die()
    {
        IsDead = true;
        HideHealthBar();
        GiveRewards();

        GetComponent<EnemyDeathNotifier>().NotifyDied();

        Transform player = PlayerMovement.Instance != null ? PlayerMovement.Instance.transform : null;
        GetComponent<EnemyDeathAnimation>().PlayDeathAnimation(player);
    }

    private void GiveRewards()
    {
        if (PlayerMovement.Instance == null)
        {
            return;
        }

        if (PlayerMovement.Instance.TryGetComponent(out PlayerMoney money))
        {
            money.AddGold(goldReward);
        }

        if (PlayerMovement.Instance.TryGetComponent(out PlayerStats stats))
        {
            stats.GainExperience(expReward);
        }
    }
}
