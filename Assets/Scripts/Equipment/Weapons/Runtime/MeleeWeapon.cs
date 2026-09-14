using System.Collections.Generic;
using RougeLite.Combat.Damage;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>A weapon that swings or thrusts. Every enemy is hit once per attack.</summary>
public class MeleeWeapon : Weapon
{
    // A swing starts and ends a little outside the arc in which it hits.
    private const float ExtraSwing = 15f;
    private const float PullBackShare = 0.15f;
    private const float LungeShare = 0.5f;

    private static readonly List<Collider2D> Touched = new List<Collider2D>();

    private enum Phase { Ready, WindUp, Strike, Recover }

    [FormerlySerializedAs("slashAnimPrefab")]
    [SerializeField] private GameObject slashPrefab;

    private readonly HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();

    private Phase phase = Phase.Ready;
    private float phaseStart;
    private Vector2 attackAim;
    private bool swingsUp = true;

    public override Vector2? LockedAim => phase == Phase.Ready ? null : attackAim;

    public override float Raise
    {
        get
        {
            float rest = base.Raise;
            if (IsThrust) return phase == Phase.Ready ? rest : 0f;

            float half = Definition.SlashArcDegrees / 2f + ExtraSwing;
            float start = swingsUp ? -half : half;
            return Follow(rest, start, -start);
        }
    }

    public override float Push => IsThrust
        ? Follow(0f, -PullBackShare, LungeShare) * Definition.ThrustDistance
        : 0f;

    private bool IsThrust => Definition.AttackType == WeaponAttackType.Thrust;

    protected override void Attack()
    {
        alreadyHit.Clear();
        attackAim = PlayerMovement.Instance.LastAimDirection;
        swingsUp = !swingsUp;
        Enter(Phase.WindUp);
    }

    private void OnDisable()
    {
        phase = Phase.Ready;
    }

    private void Update()
    {
        if (phase == Phase.Strike)
        {
            HitEnemies();
        }

        if (phase == Phase.Ready || Time.time < phaseStart + DurationOf(phase))
        {
            return;
        }

        switch (phase)
        {
            case Phase.WindUp:
                Enter(Phase.Strike);
                if (!IsThrust) ShowSlash();
                break;
            case Phase.Strike:
                Enter(Phase.Recover);
                break;
            default:
                Enter(Phase.Ready);
                break;
        }
    }

    private void Enter(Phase next)
    {
        phase = next;
        phaseStart = Time.time;
    }

    private float DurationOf(Phase which)
    {
        switch (which)
        {
            case Phase.WindUp: return Definition.AnticipationDuration;
            case Phase.Strike: return Definition.ActiveDuration;
            case Phase.Recover: return Definition.RecoveryDuration;
            default: return 0f;
        }
    }

    // Moves from rest to the start of the strike, through it, and back to rest.
    private float Follow(float rest, float start, float end)
    {
        float duration = DurationOf(phase);
        float progress = duration > 0f ? Mathf.Clamp01((Time.time - phaseStart) / duration) : 1f;
        float eased = 1f - (1f - progress) * (1f - progress);

        switch (phase)
        {
            case Phase.WindUp: return Mathf.Lerp(rest, start, eased);
            case Phase.Strike: return Mathf.Lerp(start, end, eased);
            case Phase.Recover: return Mathf.Lerp(end, rest, eased);
            default: return rest;
        }
    }

    private void HitEnemies()
    {
        Vector2 center = Holder.Center;
        if (IsThrust)
        {
            var size = new Vector2(Definition.ThrustDistance, Definition.ThrustWidth);
            Physics2D.OverlapBox(center + attackAim * (size.x / 2f), size, WeaponPose.AngleOf(attackAim), ContactFilter2D.noFilter, Touched);
        }
        else
        {
            Physics2D.OverlapCircle(center, Definition.SlashRange + Holder.Reach, ContactFilter2D.noFilter, Touched);
        }

        foreach (Collider2D touched in Touched)
        {
            var target = touched.GetComponentInParent<IDamageable>();
            if (target == null || touched.CompareTag("Player") || alreadyHit.Contains(target))
            {
                continue;
            }

            Vector2 point = touched.ClosestPoint(center);
            bool isInArc = IsThrust || point == center || Vector2.Angle(attackAim, point - center) <= Definition.SlashArcDegrees / 2f;
            if (isInArc && !Walls.AreBetween(PlayerMovement.Instance.Body.bounds.center, point))
            {
                Hit(target, touched);
            }
        }
    }

    private void Hit(IDamageable target, Collider2D touched)
    {
        alreadyHit.Add(target);
        PlayerDamage.Hit(target, RollDamage());

        Knockback knockback = touched.GetComponentInParent<Knockback>();
        if (knockback != null && Definition.Knockback > 0f)
        {
            knockback.GetKnockedBack(PlayerMovement.Instance.transform, Definition.Knockback);
        }
    }

    private void ShowSlash()
    {
        if (slashPrefab == null)
        {
            return;
        }

        GameObject slash = SlashEffectPool.Instance.Get(slashPrefab, Holder.Center, Quaternion.identity, Holder.transform);

        // The picture sweeps clockwise, so it has to be turned over for the other way.
        bool isClockwise = swingsUp == attackAim.x < 0f;
        slash.GetComponent<SlashAnim>().Play(WeaponPose.AngleOf(attackAim), Vector2.Distance(Holder.Pose.Tip, Holder.Center), !isClockwise);
    }
}
