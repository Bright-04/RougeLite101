using UnityEngine;

/// <summary>How clearly the rock around the rooms shows: solid next to them, almost gone far away.</summary>
public static class RockFade
{
    private const float SolidUntil = 2.5f;
    private const float FadeLength = 4.5f;
    private const float Weakest = 0.15f;
    private const float Diagonal = 1.414f;

    /// <summary>One value from 0 to 1 for every cell of the area. The first is its lower left cell.</summary>
    public static float[,] Strengths(FloorGrid grid, RectInt area)
    {
        float[,] values = Distances(grid, area);
        for (int x = 0; x < area.width; x++)
        {
            for (int y = 0; y < area.height; y++)
            {
                values[x, y] = Mathf.Lerp(1f, Weakest, (values[x, y] - SolidUntil) / FadeLength);
            }
        }

        return values;
    }

    // Steps to the nearest ground. Two sweeps in opposite directions are enough to reach every cell from all sides.
    private static float[,] Distances(FloorGrid grid, RectInt area)
    {
        float[,] distances = new float[area.width, area.height];
        for (int x = 0; x < area.width; x++)
        {
            for (int y = 0; y < area.height; y++)
            {
                distances[x, y] = grid.IsInside(area.position + new Vector2Int(x, y)) ? 0f : float.MaxValue;
            }
        }

        for (int y = 0; y < area.height; y++)
        {
            for (int x = 0; x < area.width; x++)
            {
                TakeFromNeighbours(distances, x, y, 1);
            }
        }

        for (int y = area.height - 1; y >= 0; y--)
        {
            for (int x = area.width - 1; x >= 0; x--)
            {
                TakeFromNeighbours(distances, x, y, -1);
            }
        }

        return distances;
    }

    private static void TakeFromNeighbours(float[,] distances, int x, int y, int direction)
    {
        Take(distances, x, y, x - direction, y, 1f);
        Take(distances, x, y, x, y - direction, 1f);
        Take(distances, x, y, x - 1, y - direction, Diagonal);
        Take(distances, x, y, x + 1, y - direction, Diagonal);
    }

    private static void Take(float[,] distances, int x, int y, int fromX, int fromY, float step)
    {
        if (fromX >= 0 && fromX < distances.GetLength(0) && fromY >= 0 && fromY < distances.GetLength(1))
        {
            distances[x, y] = Mathf.Min(distances[x, y], distances[fromX, fromY] + step);
        }
    }
}
