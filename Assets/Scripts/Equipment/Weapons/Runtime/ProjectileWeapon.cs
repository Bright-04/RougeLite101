using UnityEngine;

/// <summary>A bow, gun, staff or wand: shoots from its tip.</summary>
public class ProjectileWeapon : Weapon
{
    private const int ShotOrder = 5;

    protected override void Attack()
    {
        // The input arrives before the holder has followed this frame's aim.
        Holder.PlaceWeapon();

        int count = Mathf.Max(1, Definition.ProjectileCount);
        float step = count > 1 ? Definition.SpreadAngle / (count - 1) : 0f;
        float first = -step * (count - 1) / 2f;

        for (int i = 0; i < count; i++)
        {
            Shoot(Quaternion.Euler(0f, 0f, first + step * i) * Holder.Aim);
        }
    }

    private void Shoot(Vector2 direction)
    {
        GameObject shot = ProjectilePool.Instance.Get(Definition.ProjectilePrefab, Holder.Pose.Tip, Quaternion.identity);
        shot.GetComponent<PlayerProjectile>().Launch(direction, RollDamage(), Definition.ProjectileSpeed, Definition.Range);
        shot.GetComponentInChildren<SpriteRenderer>().sortingOrder = ShotOrder;
        shot.SetActive(true);
    }
}
