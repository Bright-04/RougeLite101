using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The way to one goal from every cell around it. All enemies who want to reach the goal share it,
/// so the map is only made again when the goal moves to another cell.
/// </summary>
public class RouteMap
{
    private const int Range = 45;
    private const float DiagonalStep = 1.4142f;

    // Walking beside a wall costs more, so routes leave room for wide bodies.
    private const float WallPenalty = 4f;

    private static readonly Vector2Int[] Steps =
    {
        Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left,
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, -1), new Vector2Int(-1, 1)
    };

    private readonly FloorGrid grid;
    private readonly Dictionary<Vector2Int, float> costs = new Dictionary<Vector2Int, float>();
    private readonly Dictionary<Vector2Int, Vector2Int> next = new Dictionary<Vector2Int, Vector2Int>();
    private readonly SortedSet<(float cost, int x, int y)> open = new SortedSet<(float cost, int x, int y)>();

    private Vector2Int goal;
    private bool hasGoal;

    public RouteMap(FloorGrid grid)
    {
        this.grid = grid;
    }

    public void SetGoal(Vector2Int cell)
    {
        if (hasGoal && cell == goal)
        {
            return;
        }

        goal = cell;
        hasGoal = true;
        FindRoutes();
    }

    /// <summary>The farthest point of the route that a round body can walk to in a straight line.</summary>
    /// <returns>False if there is no way to the goal.</returns>
    public bool TryGetNextPoint(Vector2 from, float radius, out Vector2 point)
    {
        point = from;
        Vector2Int cell = FloorGrid.CellAt(from);
        if (!hasGoal || !costs.ContainsKey(cell))
        {
            return false;
        }

        bool hasPoint = false;
        while (next.TryGetValue(cell, out Vector2Int following))
        {
            Vector2 candidate = FloorGrid.CenterOf(following);
            if (hasPoint && !grid.HasClearLine(from, candidate, radius))
            {
                break;
            }

            point = candidate;
            hasPoint = true;
            cell = following;
        }

        return hasPoint;
    }

    private void FindRoutes()
    {
        costs.Clear();
        next.Clear();
        open.Clear();
        if (!grid.IsWalkable(goal))
        {
            return;
        }

        costs[goal] = 0f;
        open.Add((0f, goal.x, goal.y));
        while (open.Count > 0)
        {
            (float cost, int x, int y) best = open.Min;
            open.Remove(best);
            Vector2Int cell = new Vector2Int(best.x, best.y);
            foreach (Vector2Int step in Steps)
            {
                Visit(cell, cell + step, best.cost + CostOf(cell + step, step));
            }
        }
    }

    private void Visit(Vector2Int from, Vector2Int cell, float cost)
    {
        if (!CanStep(from, cell) || Mathf.Abs(cell.x - goal.x) > Range || Mathf.Abs(cell.y - goal.y) > Range)
        {
            return;
        }

        if (costs.TryGetValue(cell, out float known))
        {
            if (known <= cost)
            {
                return;
            }

            open.Remove((known, cell.x, cell.y));
        }

        costs[cell] = cost;
        next[cell] = from;
        open.Add((cost, cell.x, cell.y));
    }

    // A diagonal step must not cut a corner.
    private bool CanStep(Vector2Int from, Vector2Int to)
    {
        return grid.IsWalkable(to) &&
               grid.IsWalkable(new Vector2Int(from.x, to.y)) &&
               grid.IsWalkable(new Vector2Int(to.x, from.y));
    }

    private float CostOf(Vector2Int cell, Vector2Int step)
    {
        float cost = step.x != 0 && step.y != 0 ? DiagonalStep : 1f;
        foreach (Vector2Int side in Steps)
        {
            if (!grid.IsWalkable(cell + side))
            {
                return cost + WallPenalty;
            }
        }

        return cost;
    }
}
