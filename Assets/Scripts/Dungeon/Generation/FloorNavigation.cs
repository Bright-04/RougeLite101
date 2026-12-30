using UnityEngine;

/// <summary>Tells enemies how to get around the current floor. Without a floor, everything counts as free.</summary>
public class FloorNavigation
{
    private const int PlacesToTry = 12;
    private const int SearchDistance = 6;
    private const int HalvingSteps = 6;

    private readonly FloorGrid grid;
    private readonly RouteMap routeToPlayer;

    public FloorNavigation(FloorGrid grid)
    {
        this.grid = grid;
        routeToPlayer = new RouteMap(grid);
    }

    public static FloorNavigation Current { get; set; }

    /// <summary>The point to walk to now, to get to the target. Around corners it follows the way to the player.</summary>
    public static Vector2 NextPoint(Vector2 from, Vector2 target, float radius)
    {
        if (Current == null || PlayerMovement.Instance == null || Current.grid.HasClearLine(from, target, radius))
        {
            return target;
        }

        Current.routeToPlayer.SetGoal(Current.CellOfPlayer());
        return Current.routeToPlayer.TryGetNextPoint(from, radius, out Vector2 point) ? point : target;
    }

    public static bool HasClearLine(Vector2 from, Vector2 to, float radius = 0f)
    {
        return Current == null || Current.grid.HasClearLine(from, to, radius);
    }

    /// <summary>A random free place that a round body can walk to in a straight line.</summary>
    public static bool TryGetPlaceNear(Vector2 origin, float distance, float radius, out Vector2 place)
    {
        for (int i = 0; i < PlacesToTry; i++)
        {
            place = origin + Random.insideUnitCircle * distance;
            if (HasClearLine(origin, place, radius))
            {
                return true;
            }
        }

        place = origin;
        return false;
    }

    /// <summary>The free place closest to a point, for a body that has to appear or land there.</summary>
    public static Vector2 NearestFreePlace(Vector2 point, float radius)
    {
        return Current == null ? point : Current.FindNearestFreePlace(point, radius);
    }

    private Vector2 FindNearestFreePlace(Vector2 point, float radius)
    {
        if (grid.HasRoomFor(point, radius))
        {
            return point;
        }

        Vector2Int center = FloorGrid.CellAt(point);
        Vector2 nearest = point;
        float nearestDistance = float.PositiveInfinity;
        for (int x = -SearchDistance; x <= SearchDistance; x++)
        {
            for (int y = -SearchDistance; y <= SearchDistance; y++)
            {
                Vector2 candidate = FloorGrid.CenterOf(center + new Vector2Int(x, y));
                float distance = Vector2.Distance(candidate, point);
                if (distance < nearestDistance && grid.HasRoomFor(candidate, radius))
                {
                    nearest = candidate;
                    nearestDistance = distance;
                }
            }
        }

        // From the middle of the cell up to the wall, so a place that follows the player moves smoothly.
        nearest = MoveWhileFree(nearest, new Vector2(point.x, nearest.y), radius);
        return MoveWhileFree(nearest, new Vector2(nearest.x, point.y), radius);
    }

    private Vector2 MoveWhileFree(Vector2 from, Vector2 to, float radius)
    {
        if (grid.HasClearLine(from, to, radius))
        {
            return to;
        }

        for (int i = 0; i < HalvingSteps; i++)
        {
            Vector2 middle = (from + to) * 0.5f;
            if (grid.HasClearLine(from, middle, radius))
            {
                from = middle;
            }
            else
            {
                to = middle;
            }
        }

        return from;
    }

    // The player's body can reach over the edge of an obstacle's cell.
    private Vector2Int CellOfPlayer()
    {
        return FloorGrid.CellAt(FindNearestFreePlace(PlayerMovement.Instance.Body.bounds.center, 0f));
    }
}
