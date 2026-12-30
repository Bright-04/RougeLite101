using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>A stick gives a direction but no place. This finds the place for spells that need one.</summary>
public static class StickAim
{
    private const float Range = 8f;
    private const float MaxAngle = 25f;

    // Without an enemy in the direction the spell lands here.
    private const float FreeDistance = 4f;

    public static Vector2 FindTarget(Vector2 origin, Vector2 direction)
    {
        IEnumerable<Vector2> enemies = Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None)
            .Where(enemy => !enemy.IsDead)
            .Select(enemy => (Vector2)enemy.GetComponent<Collider2D>().bounds.center)
            .Where(center => FloorNavigation.HasClearLine(origin, center));
        return Choose(origin, direction, enemies);
    }

    /// <summary>The nearest enemy that lies roughly in the direction.</summary>
    public static Vector2 Choose(Vector2 origin, Vector2 direction, IEnumerable<Vector2> enemies)
    {
        return enemies
            .Where(enemy => Vector2.Distance(origin, enemy) <= Range && Vector2.Angle(direction, enemy - origin) <= MaxAngle)
            .OrderBy(enemy => Vector2.Distance(origin, enemy))
            .DefaultIfEmpty(origin + direction.normalized * FreeDistance)
            .First();
    }
}
