using UnityEngine;

/// <summary>Chooses walkable places for a slime to go to, and which way it looks.</summary>
public class SlimeMovement
{
    private readonly SlimeBehaviorProfile profile;
    private readonly DungeonNavigationProvider navigation;
    private readonly SlimePathFinding pathFinding;
    private readonly Rigidbody2D body;

    private float nextPathRefreshTime;
    private float facingLockEndTime;

    public SlimeMovement(SlimeBehaviorProfile profile, DungeonNavigationProvider navigation, SlimePathFinding pathFinding, Rigidbody2D body)
    {
        this.profile = profile;
        this.navigation = navigation;
        this.pathFinding = pathFinding;
        this.body = body;
    }

    /// <summary>Always up, down, left or right.</summary>
    public Vector2 Facing { get; private set; } = Vector2.down;

    public float Speed => pathFinding.CurrentSpeed;

    public bool HasTarget => pathFinding.HasTarget;

    /// <summary>Moves a slime that spawned inside a wall to a free place nearby.</summary>
    /// <returns>False if there is no free place.</returns>
    public bool TryLeaveWall()
    {
        if (!navigation.TryGetNearestWalkablePoint(body.position, profile.spawnSnapRadius, out Vector3 point))
        {
            return false;
        }

        body.transform.position = point;
        body.position = point;
        return true;
    }

    public void WanderNearby()
    {
        if (navigation.TryGetRandomWalkablePointNear(body.position, profile.wanderRadius, profile.walkablePointAttempts, out Vector3 point))
        {
            MoveTo(point, profile.wanderSpeedMultiplier);
        }
        else
        {
            Stop();
        }
    }

    /// <summary>Follows a moving target. Only looks for a new path every now and then.</summary>
    public void Follow(Vector2 target, float speedMultiplier)
    {
        if (HasTarget && Time.time < nextPathRefreshTime)
        {
            return;
        }

        nextPathRefreshTime = Time.time + Random.Range(profile.pathRefreshIntervalMin, profile.pathRefreshIntervalMax);
        if (navigation.TryGetNearestWalkablePoint(target, profile.targetSnapRadius, out Vector3 point))
        {
            MoveTo(point, speedMultiplier);
        }
        else
        {
            Stop();
        }
    }

    public void Stop()
    {
        pathFinding.StopMoving();
    }

    public void LookWhereItGoes()
    {
        if (HasTarget)
        {
            TurnTo(pathFinding.TargetPosition - body.position);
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

    private void MoveTo(Vector2 target, float speedMultiplier)
    {
        pathFinding.MoveTo(target, speedMultiplier);
        LookWhereItGoes();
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
