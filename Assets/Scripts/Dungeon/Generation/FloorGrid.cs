using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum CellKind
{
    Outside,
    Ground,
    Wall,
    Obstacle
}

/// <summary>Knows what every cell of a floor is. Cell (0, 0) covers the world from (0, 0) to (1, 1).</summary>
public class FloorGrid
{
    private const float LineStep = 0.25f;

    private readonly CellKind[,] cells;

    public FloorGrid(FloorPlan plan)
    {
        Bounds = BoundsOf(plan);
        cells = new CellKind[Bounds.width, Bounds.height];

        foreach (RoomPlan room in plan.Rooms)
        {
            Fill(room.Floor, CellKind.Ground);
            foreach (ObstaclePlan obstacle in room.Obstacles)
            {
                Fill(Cells(obstacle.Area), CellKind.Obstacle);
            }
        }

        foreach (CorridorPlan corridor in plan.Corridors)
        {
            Fill(Cells(corridor.Area), CellKind.Ground);
        }

        AddWalls();
    }

    /// <summary>The rectangle around all ground and walls.</summary>
    public RectInt Bounds { get; }

    public CellKind this[Vector2Int cell] => Bounds.Contains(cell)
        ? cells[cell.x - Bounds.x, cell.y - Bounds.y]
        : CellKind.Outside;

    public static Vector2Int CellAt(Vector2 world)
    {
        return Vector2Int.FloorToInt(world);
    }

    public static Vector2 CenterOf(Vector2Int cell)
    {
        return cell + new Vector2(0.5f, 0.5f);
    }

    public bool IsWalkable(Vector2Int cell)
    {
        return this[cell] == CellKind.Ground;
    }

    /// <summary>True for ground, also where an obstacle stands on it.</summary>
    public bool IsInside(Vector2Int cell)
    {
        return this[cell] == CellKind.Ground || this[cell] == CellKind.Obstacle;
    }

    /// <summary>True if a round body fits there without touching a wall or an obstacle.</summary>
    public bool HasRoomFor(Vector2 point, float radius)
    {
        Vector2Int min = CellAt(point - Vector2.one * radius);
        Vector2Int max = CellAt(point + Vector2.one * radius);
        for (int x = min.x; x <= max.x; x++)
        {
            for (int y = min.y; y <= max.y; y++)
            {
                if (IsWalkable(new Vector2Int(x, y)))
                {
                    continue;
                }

                Vector2 nearest = new Vector2(Mathf.Clamp(point.x, x, x + 1), Mathf.Clamp(point.y, y, y + 1));
                if ((nearest - point).sqrMagnitude <= radius * radius)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>True if a round body can go straight from one point to the other.</summary>
    public bool HasClearLine(Vector2 from, Vector2 to, float radius)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(from, to) / LineStep));
        for (int i = 0; i <= steps; i++)
        {
            if (!HasRoomFor(Vector2.Lerp(from, to, i / (float)steps), radius))
            {
                return false;
            }
        }

        return true;
    }

    private static RectInt BoundsOf(FloorPlan plan)
    {
        List<RectInt> areas = plan.Rooms.Select(room => room.Area).Concat(plan.Corridors.Select(corridor => corridor.Area)).ToList();
        int xMin = areas.Min(area => area.xMin) - 1;
        int yMin = areas.Min(area => area.yMin) - 1;
        return new RectInt(xMin, yMin, areas.Max(area => area.xMax) + 1 - xMin, areas.Max(area => area.yMax) + 1 - yMin);
    }

    private void AddWalls()
    {
        foreach (Vector2Int cell in Bounds.allPositionsWithin)
        {
            if (this[cell] == CellKind.Outside && Cells(new RectInt(cell, Vector2Int.one).Grown(1)).Any(IsInside))
            {
                Set(cell, CellKind.Wall);
            }
        }
    }

    private void Fill(IEnumerable<Vector2Int> area, CellKind kind)
    {
        foreach (Vector2Int cell in area)
        {
            Set(cell, kind);
        }
    }

    private void Set(Vector2Int cell, CellKind kind)
    {
        cells[cell.x - Bounds.x, cell.y - Bounds.y] = kind;
    }

    private static IEnumerable<Vector2Int> Cells(RectInt area)
    {
        foreach (Vector2Int cell in area.allPositionsWithin)
        {
            yield return cell;
        }
    }
}
