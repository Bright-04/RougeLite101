using System;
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

    [Tooltip("Height of the drawn head above the position. Damage numbers and the health bar appear there.")]
    [SerializeField] private float headHeight = 1f;

    [Header("Rewards")]
    [SerializeField] private int goldReward = 10;
    [SerializeField] private float expReward = 5f;

    /// <summary>A hit that the enemy survived.</summary>
    public event Action Damaged;

    private Knockback knockback;
    private Flash flash;
    private bool isDdaApplied;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }
    public Vector3 HeadPosition => transform.position + Vector3.up * headHeight;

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
        maxHealth = Mathf.Max(1, Mathf.RoundToInt(modifiers.ScaleHealth(maxHealth, IsBoss)));
        CurrentHealth = maxHealth;
    }

    public bool TakeDamage(int damage)
    {
        if (IsDead || !CanTakeDamage)
        {
            return false;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        UpdateHealthBar();

        if (CurrentHealth == 0)
        {
            Die();
            return true;
        }

        ReactToHit();
        return true;
    }

    protected virtual bool CanTakeDamage => true;

    protected virtual bool IsBoss => false;

    protected virtual void ShowHealthBar()
    {
    }

    protected virtual void UpdateHealthBar()
    {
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
            flash.Play();
        }

        Damaged?.Invoke();
    }

    private void Die()
    {
        IsDead = true;
        HideHealthBar();
        AudioPlayer.Play(Sound.EnemyDeath);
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
            AudioPlayer.Play(Sound.Gold);
        }

        if (PlayerMovement.Instance.TryGetComponent(out PlayerStats stats))
        {
            stats.GainExperience(expReward);
        }
    }
}
