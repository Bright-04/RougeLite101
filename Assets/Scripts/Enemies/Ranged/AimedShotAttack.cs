using System.Collections;
using UnityEngine;

/// <summary>Shoots one or more projectiles at the target, aiming again before each shot.</summary>
public class AimedShotAttack : EnemyAttack
{
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField, Min(1)] private int projectileCount = 1;
    [SerializeField] private float projectileSpeed = 6f;
    [SerializeField, Min(0f)] private float delayBetweenShots = 0.15f;

    public override IEnumerator Perform(Transform target)
    {
        for (int i = 0; i < projectileCount && target != null; i++)
        {
            if (i > 0)
            {
                yield return new WaitForSeconds(delayBetweenShots);
            }

            Instantiate(projectilePrefab, muzzle.position, Quaternion.identity)
                .Launch(target.position - muzzle.position, projectileSpeed);
        }
    }
}
