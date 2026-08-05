using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Creates the ground and the obstacles of a room.
/// The middle of every side always has ground, so a corridor can arrive there.
/// </summary>
public static class RoomShapes
{
    private const int ObstacleDistance = 3;
    private const int GroundPerObstacle = 90;
    private const int PlacesToTry = 60;

    /// <summary>The size of a new room in cells. Both numbers are odd, so the room has a middle cell.</summary>
    public static Vector2Int ChooseSize(RoomShape shape, RoomType type, System.Random random)
    {
        switch (shape)
        {
            case RoomShape.LShape: return new Vector2Int(21, 19);
            case RoomShape.Cross: return new Vector2Int(23, 21);
            case RoomShape.Round: return new Vector2Int(21, 21);
            case RoomShape.PillarHall: return new Vector2Int(23, 19);
            case RoomShape.WideArena: return new Vector2Int(29, 21);
            case RoomShape.BossArena: return new Vector2Int(31, 23);
            default:
                return type == RoomType.Fight
                    ? new Vector2Int(OddBetween(19, 23, random), OddBetween(15, 17, random))
                    : new Vector2Int(OddBetween(15, 19, random), OddBetween(13, 15, random));
        }
    }

    public static void AddGround(RoomPlan room, System.Random random)
    {
        RectInt area = room.Area;
        bool isCutLeft = random.Next(2) == 0;
        bool isCutBelow = random.Next(2) == 0;

        foreach (Vector2Int cell in area.allPositionsWithin)
        {
            Vector2Int fromCenter = cell - room.Center;
            bool isGround = true;
            switch (room.Shape)
            {
                case RoomShape.LShape:
                    // The cut starts next to the corridors, which are two cells to each side of the middle.
                    bool isInCutColumns = isCutLeft ? fromCenter.x < -2 : fromCenter.x > 2;
                    bool isInCutRows = isCutBelow ? fromCenter.y < -2 : fromCenter.y > 2;
                    isGround = !(isInCutColumns && isInCutRows);
                    break;
                case RoomShape.Cross:
                    isGround = Mathf.Abs(fromCenter.x) <= 5 || Mathf.Abs(fromCenter.y) <= 5;
                    break;
                case RoomShape.Round:
                    float x = fromCenter.x / (area.width * 0.5f);
                    float y = fromCenter.y / (area.height * 0.5f);
                    isGround = x * x + y * y <= 1f;
                    break;
            }

            if (isGround)
            {
                room.Floor.Add(cell);
            }
        }
    }

    public static void AddObstacles(RoomPlan room, IReadOnlyList<Vector2Int> sizes, Vector2Int pillarSize, System.Random random)
    {
        if (room.Shape == RoomShape.PillarHall)
        {
            AddPillars(room, pillarSize, random);
        }
        else if (room.Shape != RoomShape.BossArena && sizes.Count > 0)
        {
            AddScatteredObstacles(room, sizes, random);
        }
    }

    private static void AddPillars(RoomPlan room, Vector2Int size, System.Random random)
    {
        RectInt area = room.Area;
        List<Vector2Int> places = new List<Vector2Int>();
        foreach (int x in new[] { 4, area.width - 4 - size.x })
        {
            foreach (int y in new[] { 3, (area.height - size.y) / 2, area.height - 3 - size.y })
            {
                places.Add(new Vector2Int(x, y));
            }
        }

        if (random.Next(2) == 0)
        {
            int middle = (area.width - size.x) / 2;
            places.Add(new Vector2Int(middle, 3));
            places.Add(new Vector2Int(middle, area.height - 3 - size.y));
        }

        foreach (Vector2Int place in places)
        {
            TryAddObstacle(room, ObstaclePlan.Pillar, new RectInt(area.position + place, size));
        }
    }

    private static void AddScatteredObstacles(RoomPlan room, IReadOnlyList<Vector2Int> sizes, System.Random random)
    {
        int wanted = Mathf.Max(2, room.Floor.Count / GroundPerObstacle);
        for (int i = 0; i < PlacesToTry && room.Obstacles.Count < wanted; i++)
        {
            int kind = random.Next(sizes.Count);
            Vector2Int place = new Vector2Int(
                random.Next(room.Area.xMin, room.Area.xMax),
                random.Next(room.Area.yMin, room.Area.yMax));
            TryAddObstacle(room, kind, new RectInt(place, sizes[kind]));
        }
    }

    // Free ground on all sides also keeps the obstacle away from doors, and leaves a way around it.
    private static void TryAddObstacle(RoomPlan room, int kind, RectInt area)
    {
        RectInt withSpace = area.Grown(ObstacleDistance);
        foreach (Vector2Int cell in withSpace.allPositionsWithin)
        {
            if (!room.Floor.Contains(cell))
            {
                return;
            }
        }

        if (!room.Obstacles.Any(other => withSpace.Overlaps(other.Area)))
        {
            room.Obstacles.Add(new ObstaclePlan(kind, area));
        }
    }

    private static int OddBetween(int min, int max, System.Random random)
    {
        return min + 2 * random.Next((max - min) / 2 + 1);
    }
}
