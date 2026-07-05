using UnityEngine;

/// <summary>Enemy health that uses the boss bar, can be invulnerable, and adapts to the player only a little.</summary>
public class BossHealth : EnemyHealth
{
    private const float MinHealthMultiplier = 0.8f;
    private const float MaxHealthMultiplier = 1.25f;

    [Header("Boss")]
    [SerializeField] private string bossName = "Boss";

    private bool isInvulnerable;

    protected override bool CanTakeDamage => !isInvulnerable;

    public void SetInvulnerable(bool value)
    {
        isInvulnerable = value;
    }

    protected override float LimitHealthMultiplier(float multiplier)
    {
        return Mathf.Clamp(multiplier, MinHealthMultiplier, MaxHealthMultiplier);
    }

    protected override void ShowHealthBar()
    {
        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.Initialize(MaxHealth, bossName);
        }
    }

    protected override void UpdateHealthBar()
    {
        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.SetHealth(CurrentHealth);
        }
    }

    protected override void HideHealthBar()
    {
        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.HideHealthBar();
        }
    }
}
