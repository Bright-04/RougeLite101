using UnityEngine;
using RougeLite.Combat.Damage;

[RequireComponent(typeof(EnemyDeathNotifier))]
public class BnnyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private string bossName = "Bnny";
    [SerializeField] private float maxHealth = 150f;
    [SerializeField] private float expReward = 12;
    [SerializeField] private int goldReward = 100;
    //[SerializeField] private EnemyHealthBar healthBar;

    private float currentHealth;
    public float CurrentHealth => currentHealth;
    private Knockback knockback;
    private Flash flash;
    private EnemyDeathNotifier notifier;
    private EnemyDeathAnimation deathAnimation; // optional
    private bool dead;

    private void Awake()
    {
        flash = GetComponent<Flash>();
        knockback = GetComponent<Knockback>();
        notifier = GetComponent<EnemyDeathNotifier>();
        deathAnimation = GetComponent<EnemyDeathAnimation>(); // can be null
    }

    private void Start()
    {
        currentHealth = maxHealth;

        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.Initialize(maxHealth, bossName);
        }
    }

    public void TakeDamage(int damage)
    {
        if (dead) return;

        currentHealth -= damage;

        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.SetHealth(currentHealth);
        }   

        if (knockback)
        {
            knockback.GetKnockedBack(PlayerMovement.Instance.transform, 15f);
        }

        if (flash)
        {
            StartCoroutine(flash.FlashRoutine());
        }

        if (currentHealth <= 0)
        {
            Die();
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

    private void Die()
    {
        if (dead) return;
        dead = true;

        GiveReward();

        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.HideHealthBar();
        }

        notifier?.NotifyDied();

        if (deathAnimation != null)
        {
            deathAnimation.PlayDeathAnimation(PlayerMovement.Instance.transform);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            Die();
        }
    }
}
