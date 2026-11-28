using UnityEngine;

/// <summary>Enemy health that uses the boss bar, can be invulnerable, and adapts to the player only a little.</summary>
public class BossHealth : EnemyHealth
{
    [Header("Boss")]
    [SerializeField] private string bossName = "Boss";

    [Tooltip("Height of the drawing above the position in its tallest attack. The camera keeps this below the boss bar.")]
    [SerializeField] private float viewHeight = 4f;

    private bool isInvulnerable;

    /// <summary>The highest point that the player has to see.</summary>
    public float ViewTop => transform.position.y + viewHeight;

    public bool IsBelowHalf => CurrentHealth * 2 < MaxHealth;

    protected override bool CanTakeDamage => !isInvulnerable;

    protected override bool IsBoss => true;

    public void SetInvulnerable(bool value)
    {
        isInvulnerable = value;
    }

    // The HUD outlives the dungeon, for example when the player dies in this fight.
    private void OnDestroy()
    {
        HideHealthBar();
    }

    protected override void ShowHealthBar()
    {
        CameraFollow.KeepInView(this);
        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.Show(bossName);
        }
    }

    protected override void UpdateHealthBar()
    {
        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.SetHealth(CurrentHealth, MaxHealth);
        }
    }

    protected override void HideHealthBar()
    {
        if (BossHealthBar.Instance != null)
        {
            BossHealthBar.Instance.Hide();
        }
    }
}
