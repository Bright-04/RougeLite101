using System.Collections.Generic;
using UnityEngine;

/// <summary>Helpers for tests about the cells of a floor.</summary>
public static class TestCells
{
    /// <summary>All cells that can be walked to from the start without diagonal steps.</summary>
    public static HashSet<Vector2Int> Reachable(HashSet<Vector2Int> cells, Vector2Int start)
    {
        HashSet<Vector2Int> found = new HashSet<Vector2Int>();
        Queue<Vector2Int> open = new Queue<Vector2Int>();
        open.Enqueue(start);
        while (open.Count > 0)
        {
            Vector2Int cell = open.Dequeue();
            if (!cells.Contains(cell) || !found.Add(cell))
            {
                continue;
            }

            open.Enqueue(cell + Vector2Int.up);
            open.Enqueue(cell + Vector2Int.down);
            open.Enqueue(cell + Vector2Int.left);
            open.Enqueue(cell + Vector2Int.right);
        }

        return found;
    }
}
