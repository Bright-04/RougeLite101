using UnityEngine;

/// <summary>What a slime knows about the player.</summary>
public class SlimeSenses
{
    private readonly SlimeBehaviorProfile profile;
    private readonly DungeonNavigationProvider navigation;
    private readonly Rigidbody2D body;

    public SlimeSenses(SlimeBehaviorProfile profile, DungeonNavigationProvider navigation, Rigidbody2D body)
    {
        this.profile = profile;
        this.navigation = navigation;
        this.body = body;
    }

    public GameObject Player => PlayerMovement.Instance != null ? PlayerMovement.Instance.gameObject : null;

    public Vector2 PlayerPosition => PlayerMovement.Instance.transform.position;

    public float DistanceToPlayer => Player != null
        ? Vector2.Distance(body.position, PlayerPosition)
        : float.PositiveInfinity;

    /// <summary>True while a slime that already noticed the player keeps following.</summary>
    public bool IsPlayerInReach => DistanceToPlayer <= profile.loseInterestRange;

    /// <summary>True when a calm slime notices the player.</summary>
    public bool NoticesPlayer(float pace)
    {
        return DistanceToPlayer <= profile.detectionRange * pace && HasClearLineToPlayer();
    }

    public bool HasClearLineToPlayer()
    {
        return !profile.requireLineOfSight || navigation.HasLineOfSight(body.position, PlayerPosition);
    }
}
