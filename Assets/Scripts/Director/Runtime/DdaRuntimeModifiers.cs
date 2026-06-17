using System;

/// <summary>
/// Pure data container (DTO) representing active difficulty scaling multipliers.
/// This container has no logic, balancing rules, or mapping dependencies.
/// </summary>
[Serializable]
public class DdaRuntimeModifiers
{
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
}
