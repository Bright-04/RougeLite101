using UnityEngine;
using System.Collections;
using RougeLite.Combat.Damage;

public class SkeletonHealth : MonoBehaviour, IDamageable, IDdaAdaptiveEnemy
{
    [SerializeField] private int startingHealth = 20;
    [SerializeField] private int goldReward = 10;
    [SerializeField] private float expReward = 5f;

    private int currentHealth;
    private bool dead;
    private bool isDdaApplied;
    private Knockback knockback;
    private Flash flash;

    private void Awake()
    {
        knockback = GetComponent<Knockback>();
        flash = GetComponent<Flash>();
    }

    private void Start()
    {
        if (!isDdaApplied)
        {
            currentHealth = startingHealth;
        }
    }

    public void InitializeDda(DdaRuntimeModifiers modifiers)
    {
        if (isDdaApplied || modifiers == null) return;
        isDdaApplied = true;

        startingHealth = Mathf.Max(startingHealth, 150); // Enforce higher base health
        startingHealth = Mathf.RoundToInt(startingHealth * modifiers.HealthMultiplier);
        startingHealth = Mathf.Max(1, startingHealth);
        currentHealth = startingHealth;
    }


    public void TakeDamage(int damage)
    {
        if (dead) return;

        currentHealth -= damage;

        if (knockback != null && PlayerMovement.Instance != null)
        {
            knockback.GetKnockedBack(PlayerMovement.Instance.transform, 15f);
        }
        if (flash != null)
        {
            StartCoroutine(flash.FlashRoutine());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (dead) return;
        dead = true;

        // Disable movement and collision immediately
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = false;

        var skeletonAi = GetComponent<SkeletonAI>();
        if (skeletonAi != null) skeletonAi.enabled = false;

        var colliders = GetComponentsInChildren<Collider2D>();
        foreach (var col in colliders) col.enabled = false;

        EnemyDeathNotifier deathNotifier = GetComponent<EnemyDeathNotifier>();
        if (deathNotifier != null)
        {
            deathNotifier.NotifyDied();
        }
        else
        {
            DdaTelemetryService.Instance?.RecordEnemyKilled(gameObject.name);
        }

        PlayerMoney money = FindFirstObjectByType<PlayerMoney>();

        if (money != null)
            money.AddGold(goldReward);

        if (ExpManager.Instance != null)
            ExpManager.Instance.GainExperience(expReward);

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        var sprites = GetComponentsInChildren<SpriteRenderer>();
        if (sprites.Length > 0)
        {
            foreach (var s in sprites) s.color = Color.red;
            yield return new WaitForSeconds(0.1f);

            float elapsed = 0f;
            float duration = 0.5f;
            Color[] startColors = new Color[sprites.Length];
            for (int i = 0; i < sprites.Length; i++) startColors[i] = sprites[i].color;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
                for (int i = 0; i < sprites.Length; i++)
                {
                    if (sprites[i] != null)
                        sprites[i].color = new Color(startColors[i].r, startColors[i].g, startColors[i].b, alpha);
                }
                yield return null;
            }
        }
        Destroy(gameObject);
    }
}
