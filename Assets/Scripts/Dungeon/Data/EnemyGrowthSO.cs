using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>How strong the enemies of one floor are, compared to the values on their prefabs.</summary>
[Serializable]
public struct EnemyStrength
{
    public static readonly EnemyStrength Normal = new EnemyStrength(1f, 1f);

    [Min(0.1f)] public float health;
    [Min(0.1f)] public float damage;

    public EnemyStrength(float health, float damage)
    {
        this.health = health;
        this.damage = damage;
    }
}

/// <summary>How enemies grow from floor to floor.</summary>
[CreateAssetMenu(menuName = "Dungeon/Enemy Growth")]
public class EnemyGrowthSO : ScriptableObject
{
    [Tooltip("The first entry is floor 1. The entry of a boss floor is for its boss. Later floors use the last entry.")]
    [SerializeField] private EnemyStrength[] floors;

    public IReadOnlyList<EnemyStrength> Floors => floors;

    /// <param name="floor">1 is the first floor of the run.</param>
    public EnemyStrength On(int floor)
    {
        return floors[Mathf.Clamp(floor, 1, floors.Length) - 1];
    }
}
