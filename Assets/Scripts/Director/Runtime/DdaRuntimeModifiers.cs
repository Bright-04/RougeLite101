using UnityEngine;

/// <summary>How much the adaptive difficulty and the floor change rooms and enemies. 1 means no change.</summary>
public sealed class DdaRuntimeModifiers
{
    private const float MinBossMultiplier = 0.8f;
    private const float MaxBossMultiplier = 1.25f;

    private EnemyStrength floor = EnemyStrength.Normal;

    public float SpawnMultiplier { get; }
    public float HealthMultiplier { get; }
    public float DamageMultiplier { get; }
    public float SpeedMultiplier { get; }

    public DdaRuntimeModifiers(float spawn = 1f, float health = 1f, float damage = 1f, float speed = 1f)
    {
        SpawnMultiplier = spawn;
        HealthMultiplier = health;
        DamageMultiplier = damage;
        SpeedMultiplier = speed;
    }

    /// <summary>The same difficulty for enemies of this strength.</summary>
    public DdaRuntimeModifiers OnFloor(EnemyStrength strength)
    {
        return new DdaRuntimeModifiers(SpawnMultiplier, HealthMultiplier, DamageMultiplier, SpeedMultiplier) { floor = strength };
    }

    /// <summary>A room with enemies keeps at least one. The number of bosses never changes.</summary>
    public int ScaleEnemyCount(int count, bool isBossRoom)
    {
        return isBossRoom || count <= 0 ? count : Mathf.Max(1, Mathf.RoundToInt(count * SpawnMultiplier));
    }

    public float ScaleHealth(float health, bool isBoss)
    {
        return health * floor.health * (isBoss ? LimitForBoss(HealthMultiplier) : HealthMultiplier);
    }

    public float ScaleDamage(float damage, bool isBoss)
    {
        return damage * floor.damage * (isBoss ? LimitForBoss(DamageMultiplier) : DamageMultiplier);
    }

    // Bosses are the big moments of a run, so the difficulty may only change them a little.
    private static float LimitForBoss(float multiplier)
    {
        return Mathf.Clamp(multiplier, MinBossMultiplier, MaxBossMultiplier);
    }
}
