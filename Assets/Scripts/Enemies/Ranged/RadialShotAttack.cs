using System.Collections;
using UnityEngine;

/// <summary>Shoots projectiles in every direction at once.</summary>
public class RadialShotAttack : EnemyAttack
{
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField, Min(1)] private int projectileCount = 6;
    [SerializeField] private float projectileSpeed = 4f;

    public override IEnumerator Perform(Transform target)
    {
        Vector2 start = GetShotStart(muzzle);
        for (int i = 0; i < projectileCount; i++)
        {
            Vector2 direction = Quaternion.Euler(0f, 0f, 360f / projectileCount * i) * Vector2.right;
            Instantiate(projectilePrefab, start, Quaternion.identity).Launch(direction, projectileSpeed);
        }

        yield break;
    }
}
