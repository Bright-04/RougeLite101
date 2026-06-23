using UnityEngine;
using RougeLite.Combat.Damage;

[RequireComponent(typeof(EnemyDeathNotifier))]
[RequireComponent(typeof(EnemyDeathAnimation))]
public class SlimeKingHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private string bossName = "Slime King";
    [SerializeField] private float maxHealth = 200f;
    private float currentHealth;
    public float CurrentHealth => currentHealth;
    [SerializeField] private float expReward = 10;
    [SerializeField] private int goldReward = 100;

    private EnemyDeathNotifier deathNotifier;
    private EnemyDeathAnimation deathAnimation;

    private Knockback knockback;
    private Flash flash;

    private bool isDead;

    // NEW ------------------------
    private bool isInvulnerable = false;
    public void SetInvulnerable(bool value)
    {
        isInvulnerable = value;
    }
    // ----------------------------

    private void Awake()
    {
        deathNotifier = GetComponent<EnemyDeathNotifier>();
        deathAnimation = GetComponent<EnemyDeathAnimation>();
        knockback = GetComponent<Knockback>();
        flash = GetComponent<Flash>();

        currentHealth = maxHealth;

        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.Initialize(maxHealth, bossName);          
        }
    }

    // IDamageable compatible
    public void TakeDamage(int damage)
    {
        TakeDamageInternal(damage, PlayerMovement.Instance.transform);
    }

    // Optional extended version with damageSource
    public void TakeDamage(float amount, Transform damageSource)
    {
        TakeDamageInternal(amount, damageSource);
    }

    private void TakeDamageInternal(float amount, Transform source)
    {
        if (isDead) return;

        // NEW: Ignore damage while invulnerable
        if (isInvulnerable)
            return;

        currentHealth -= amount;

        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.SetHealth(currentHealth);
        }

        // effects
        if (flash != null)
            StartCoroutine(flash.FlashRoutine());

        if (knockback != null)
            knockback.GetKnockedBack(source, 12f);

        if (currentHealth <= 0f)
            Die(source);
    }

    private void CleanupSlimeKingProjectiles()
    {
        var bullets = FindObjectsByType<SlimeKingProjectile>(FindObjectsSortMode.None);
        foreach (var b in bullets)
        {
            Destroy(b.gameObject);
        }
    }

    private void GiveReward()
    {
        PlayerMoney playerMoney = FindFirstObjectByType<PlayerMoney>();

        if (playerMoney != null)
        {
            playerMoney.AddGold(goldReward);
        }
        ExpManager.Instance.GainExperience(expReward);
    }

    private void Die(Transform damageSource)
    {
        if (isDead) return;
        isDead = true;

        GiveReward();

        CleanupSlimeKingProjectiles();

        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.HideHealthBar();
        }

        deathNotifier.NotifyDied();
        deathAnimation.PlayDeathAnimation(damageSource);

    }
}
