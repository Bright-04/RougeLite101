using System;
using UnityEngine;

/// <summary>How much the adaptive difficulty currently changes rooms and enemies. 1 means no change.</summary>
[Serializable]
public class DdaRuntimeModifiers
{
    private const float MinBossMultiplier = 0.8f;
    private const float MaxBossMultiplier = 1.25f;

    public float SpawnMultiplier = 1f;
    public float HealthMultiplier = 1f;
    public float DamageMultiplier = 1f;
    public float SpeedMultiplier = 1f;

    public DdaRuntimeModifiers()
    {
    }

    public DdaRuntimeModifiers(float spawn, float health, float damage, float speed)
    {
        SpawnMultiplier = spawn;
        HealthMultiplier = health;
        DamageMultiplier = damage;
        SpeedMultiplier = speed;
    }

    public float ScaleHealth(float health, bool isBoss)
    {
        return health * (isBoss ? LimitForBoss(HealthMultiplier) : HealthMultiplier);
    }

    public float ScaleDamage(float damage, bool isBoss)
    {
        return damage * (isBoss ? LimitForBoss(DamageMultiplier) : DamageMultiplier);
    }

    // Bosses are the big moments of a run, so they may only change a little.
    private static float LimitForBoss(float multiplier)
    {
        return Mathf.Clamp(multiplier, MinBossMultiplier, MaxBossMultiplier);
    }
}
