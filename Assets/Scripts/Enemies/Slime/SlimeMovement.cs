using UnityEngine;

/// <summary>Chooses walkable places for a slime to go to, and which way it looks.</summary>
public class SlimeMovement
{
    private readonly SlimeBehaviorProfile profile;
    private readonly EnemyMover mover;

    private float facingLockEndTime;

    public SlimeMovement(SlimeBehaviorProfile profile, EnemyMover mover)
    {
        this.profile = profile;
        this.mover = mover;
    }

    /// <summary>Always up, down, left or right.</summary>
    public Vector2 Facing { get; private set; } = Vector2.down;

    public float Speed => mover.Speed;

    public bool HasTarget => mover.HasTarget;

    public void WanderNearby()
    {
        if (FloorNavigation.TryGetPlaceNear(mover.Center, profile.wanderRadius, mover.BodyRadius, out Vector2 point))
        {
            mover.MoveTo(point, profile.wanderSpeedMultiplier);
        }
        else
        {
            Stop();
        }
    }

    public void Follow(Vector2 target, float speedMultiplier)
    {
        mover.MoveTo(target, speedMultiplier);
    }

    public void Stop()
    {
        mover.Stop();
    }

    public void LookWhereItGoes()
    {
        if (HasTarget)
        {
            TurnTo(mover.Direction);
        }
    }

    /// <summary>Turns unless the slime has just turned, so it does not flicker between two directions.</summary>
    public void TurnTo(Vector2 direction)
    {
        if (Time.time >= facingLockEndTime)
        {
            TurnAtOnce(direction);
        }
    }

    public void TurnAtOnce(Vector2 direction)
    {
        Vector2 newFacing = ToCardinal(direction);
        if (direction == Vector2.zero || newFacing == Facing)
        {
            return;
        }

        Facing = newFacing;
        facingLockEndTime = Time.time + profile.facingLockDuration;
    }

    private static Vector2 ToCardinal(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            return direction.x < 0f ? Vector2.left : Vector2.right;
        }

        return direction.y < 0f ? Vector2.down : Vector2.up;
    }
}
