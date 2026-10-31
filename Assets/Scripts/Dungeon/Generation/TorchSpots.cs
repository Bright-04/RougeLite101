using System.Collections.Generic;
using UnityEngine;

/// <summary>Finds wall cells for torches: evenly spread over the straight back walls.</summary>
public static class TorchSpots
{
    private const int ShortestWall = 3;
    private const int Distance = 8;

    public static List<Vector2Int> Find(FloorGrid grid)
    {
        List<Vector2Int> spots = new List<Vector2Int>();
        RectInt bounds = grid.Bounds;
        for (int y = bounds.yMin; y < bounds.yMax; y++)
        {
            int length = 0;
            for (int x = bounds.xMin; x <= bounds.xMax; x++)
            {
                if (IsBackWall(grid, new Vector2Int(x, y)))
                {
                    length++;
                    continue;
                }

                AddAlong(new Vector2Int(x - length, y), length, spots);
                length = 0;
            }
        }

        return spots;
    }

    private static void AddAlong(Vector2Int start, int length, List<Vector2Int> spots)
    {
        if (length < ShortestWall)
        {
            return;
        }

        int count = Mathf.Max(1, length / Distance);
        for (int i = 0; i < count; i++)
        {
            spots.Add(start + Vector2Int.right * ((2 * i + 1) * length / (2 * count)));
        }
    }

    private static bool IsBackWall(FloorGrid grid, Vector2Int cell)
    {
        return grid[cell] == CellKind.Wall && WallParts.At(grid, cell) == WallPart.Top;
    }
}
