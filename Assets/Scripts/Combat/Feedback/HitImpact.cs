using UnityEngine;

/// <summary>
/// How much weight a hit gets: how long time stops, how far the camera moves
/// and how much the body is pushed out of shape.
/// It grows with the share of the health that the hit took, so small hits stay calm.
/// </summary>
public readonly struct HitImpact
{
    /// <summary>Real seconds for which time stops.</summary>
    public readonly float Freeze;

    /// <summary>Largest distance the camera shakes, in units.</summary>
    public readonly float Shake;

    /// <summary>How far the camera jumps in the direction of the hit, in units.</summary>
    public readonly float Kick;

    /// <summary>How flat the hit body gets. 0.2 is 20 percent.</summary>
    public readonly float Squash;

    private HitImpact(float freeze, float shake, float kick, float squash)
    {
        Freeze = freeze;
        Shake = shake;
        Kick = kick;
        Squash = squash;
    }

    /// <param name="share">Damage as a share of the full health.</param>
    public static HitImpact OnEnemy(float share, bool isCritical, bool isKill, bool isBoss)
    {
        share = Mathf.Clamp01(share);
        if (isKill)
        {
            return isBoss ? new HitImpact(0.2f, 0.35f, 0.3f, 0.25f) : new HitImpact(0.07f, 0.08f + 0.06f * share, 0.12f, 0.24f);
        }

        return isCritical
            ? new HitImpact(0.06f, 0.08f + 0.04f * share, 0.1f, 0.22f)
            : new HitImpact(Mathf.Lerp(0.02f, 0.045f, share), 0.05f * share, 0.06f * share, Mathf.Lerp(0.05f, 0.2f, share));
    }

    /// <param name="share">Damage as a share of the full health.</param>
    public static HitImpact OnPlayer(float share)
    {
        // Half of the health in one hit already gets the full weight.
        float weight = Mathf.Clamp01(share * 2f);
        return new HitImpact(Mathf.Lerp(0.04f, 0.12f, weight), Mathf.Lerp(0.08f, 0.3f, weight), 0f, Mathf.Lerp(0.1f, 0.25f, weight));
    }
}
