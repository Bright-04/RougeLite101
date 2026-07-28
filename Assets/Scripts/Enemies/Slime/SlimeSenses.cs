using UnityEngine;

/// <summary>What a slime knows about the player. Uses the bodies, because the player's pivot is above their body.</summary>
public class SlimeSenses
{
    private readonly SlimeBehaviorProfile profile;
    private readonly DungeonNavigationProvider navigation;
    private readonly Collider2D body;

    private Collider2D playerBody;

    public SlimeSenses(SlimeBehaviorProfile profile, DungeonNavigationProvider navigation, Collider2D body)
    {
        this.profile = profile;
        this.navigation = navigation;
        this.body = body;
    }

    public GameObject Player => FindPlayer() ? playerBody.gameObject : null;

    public Vector2 PlayerPosition => playerBody.bounds.center;

    /// <summary>Free space between the slime and the player. 0 or less when they touch.</summary>
    public float GapToPlayer => FindPlayer() ? body.Distance(playerBody).distance : float.PositiveInfinity;

    /// <summary>True while a slime that already noticed the player keeps following.</summary>
    public bool IsPlayerInReach => DistanceToPlayer <= profile.loseInterestRange;

    private float DistanceToPlayer => FindPlayer()
        ? Vector2.Distance(body.bounds.center, PlayerPosition)
        : float.PositiveInfinity;

    /// <summary>True when a calm slime notices the player.</summary>
    public bool NoticesPlayer(float pace)
    {
        return DistanceToPlayer <= profile.detectionRange * pace && HasClearLineToPlayer();
    }

    public bool HasClearLineToPlayer()
    {
        return !profile.requireLineOfSight || navigation.HasLineOfSight(body.bounds.center, PlayerPosition);
    }

    private bool FindPlayer()
    {
        if (playerBody == null && PlayerMovement.Instance != null)
        {
            playerBody = PlayerMovement.Instance.GetComponent<Collider2D>();
        }

        return playerBody != null;
    }
}
