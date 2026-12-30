using UnityEngine;

/// <summary>A bow, gun, staff or wand: shoots from its tip.</summary>
public class ProjectileWeapon : Weapon
{
    private const int ShotOrder = 5;

    // Slow weapons are the heavy ones, so the time between shots also sets the recoil.
    private const float RecoilPerSecond = 0.35f;
    private const float MaxRecoil = 0.4f;
    private const float TipRise = 60f;
    private const float CameraShare = 0.3f;

    private Spring recoil = new Spring(3.5f, 0.6f);

    public override float Push => -recoil.Value;

    public override float Raise => base.Raise + recoil.Value * TipRise;

    /// <summary>How far a shot throws the weapon back, in units.</summary>
    public static float RecoilOf(float cooldown)
    {
        return Mathf.Min(cooldown * RecoilPerSecond, MaxRecoil);
    }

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

        float distance = RecoilOf(Definition.Cooldown);
        recoil.Punch(distance);
        CameraFollow.Kick(-Holder.Aim * (distance * CameraShare));
    }

    private void Update()
    {
        recoil.Step(Time.deltaTime);
    }

    private void OnDisable()
    {
        recoil.Stop();
    }

    private void Shoot(Vector2 direction)
    {
        GameObject shot = ProjectilePool.Instance.Get(Definition.ProjectilePrefab, Holder.Pose.Tip, Quaternion.identity);
        shot.GetComponent<PlayerProjectile>().Launch(direction, RollDamage(), Definition.ProjectileSpeed, Definition.Range);
        shot.GetComponentInChildren<SpriteRenderer>().sortingOrder = ShotOrder;
        shot.SetActive(true);
    }
}
