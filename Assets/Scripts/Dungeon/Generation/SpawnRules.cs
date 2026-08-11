using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Decides which enemies appear in a room, and where.</summary>
public static class SpawnRules
{
    public const float DistanceToPlayer = 6f;

    private const float SmallestBody = 0.5f;

    /// <summary>The enemies of a room in random order.</summary>
    /// <param name="scaleTotal">Changes the total number for the adaptive difficulty.</param>
    public static List<GameObject> ChooseEnemies(RoomSpawnProfileSO profile, Func<int, int> scaleTotal, System.Random random)
    {
        int[] counts = profile.entries.Select(entry => random.Next(entry.minCount, entry.maxCount + 1)).ToArray();
        int difference = scaleTotal(counts.Sum()) - counts.Sum();

        for (; difference > 0; difference--)
        {
            counts[random.Next(counts.Length)]++;
        }

        for (; difference < 0 && counts.Sum() > 0; difference++)
        {
            // Removes the last enemy of a kind only when no kind has two.
            int fewest = counts.Any(count => count > 1) ? 2 : 1;
            int[] choices = Enumerable.Range(0, counts.Length).Where(i => counts[i] >= fewest).ToArray();
            counts[choices[random.Next(choices.Length)]]--;
        }

        return profile.entries
            .SelectMany((entry, i) => Enumerable.Repeat(entry.prefab, counts[i]))
            .OrderBy(_ => random.Next())
            .ToList();
    }

    /// <summary>A random place on free ground where the body fits, away from the player if possible.</summary>
    /// <returns>False if the body fits nowhere in the room.</returns>
    public static bool TryFindPlace(FloorGrid grid, RoomPlan room, Vector2 player, float bodyRadius, System.Random random, out Vector2 place)
    {
        List<Vector2> places = room.Floor
            .Select(FloorGrid.CenterOf)
            .Where(point => grid.HasRoomFor(point, bodyRadius))
            .ToList();
        if (places.Count == 0)
        {
            place = FloorGrid.CenterOf(room.Center);
            return false;
        }

        List<Vector2> far = places.Where(point => Vector2.Distance(point, player) >= DistanceToPlayer).ToList();
        place = far.Count > 0
            ? far[random.Next(far.Count)]
            : places.OrderByDescending(point => Vector2.Distance(point, player)).First();
        return true;
    }

    /// <summary>The circle around an enemy's solid body, relative to its position.</summary>
    public static (Vector2 center, float radius) BodyOf(GameObject prefab)
    {
        foreach (Collider2D body in prefab.GetComponentsInChildren<Collider2D>(true))
        {
            if (body.isTrigger)
            {
                continue;
            }

            Vector2 scale = body.transform.lossyScale;
            Vector2 size = body switch
            {
                BoxCollider2D box => box.size,
                CapsuleCollider2D capsule => capsule.size,
                CircleCollider2D circle => Vector2.one * (circle.radius * 2f),
                _ => Vector2.one
            };
            Vector2 half = Vector2.Scale(size, scale) * 0.5f;
            Vector2 center = (Vector2)(body.transform.position - prefab.transform.position) + Vector2.Scale(body.offset, scale);
            return (center, Mathf.Max(SmallestBody, Mathf.Abs(half.x), Mathf.Abs(half.y)));
        }

        return (Vector2.zero, SmallestBody);
    }
}
