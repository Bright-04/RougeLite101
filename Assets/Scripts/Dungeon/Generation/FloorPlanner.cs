using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Plans a floor: a main path from the start over the fights to the exit, with side branches
/// for treasure, blessing and more fights. The same seed always gives the same floor.
/// </summary>
public class FloorPlanner
{
    public const int CorridorWidth = 5;

    private const int MinCorridorLength = 4;
    private const int MaxCorridorLength = 8;
    private const int RoomDistance = 3;
    private const int MainPathFights = 3;
    private const int Attempts = 50;
    private const int WideArenaDepth = 3;

    private static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    private static readonly RoomShape[] FightShapes =
    {
        RoomShape.Rectangle, RoomShape.LShape, RoomShape.Cross, RoomShape.Round, RoomShape.PillarHall, RoomShape.WideArena
    };

    private readonly FloorSettings settings;
    private readonly System.Random random;
    private readonly FloorPlan plan;

    private FloorPlanner(FloorSettings settings, System.Random random, int seed)
    {
        this.settings = settings;
        this.random = random;
        plan = new FloorPlan(seed);
    }

    public static FloorPlan Plan(FloorSettings settings, int seed)
    {
        System.Random random = new System.Random(seed);
        for (int i = 0; i < Attempts; i++)
        {
            FloorPlanner planner = new FloorPlanner(settings, random, seed);
            if (planner.TryBuild())
            {
                return planner.Finish();
            }
        }

        return PlanStraightLine(settings, seed);
    }

    /// <summary>All rooms in one row. Always fits, so it is used when no better floor was found.</summary>
    public static FloorPlan PlanStraightLine(FloorSettings settings, int seed)
    {
        FloorPlanner planner = new FloorPlanner(settings, new System.Random(seed), seed);
        RoomPlan last = planner.AddStart();
        IEnumerable<RoomType> types = settings.IsBossFloor
            ? new[] { RoomType.Boss, RoomType.Exit }
            : new[] { RoomType.Treasure, RoomType.Blessing }
                .Concat(Enumerable.Repeat(RoomType.Fight, settings.Fights))
                .Append(RoomType.Exit);

        foreach (RoomType type in types)
        {
            last = planner.AddRoom(last, type, Vector2Int.right, MinCorridorLength);
            last.IsOnMainPath = true;
        }

        return planner.Finish();
    }

    private bool TryBuild()
    {
        RoomPlan start = AddStart();
        if (settings.IsBossFloor)
        {
            return TryAddChain(start, true, RoomType.Boss, RoomType.Exit) != null;
        }

        int mainFights = Mathf.Min(settings.Fights, MainPathFights + random.Next(2));
        RoomType[] mainPath = Enumerable.Repeat(RoomType.Fight, mainFights).Append(RoomType.Exit).ToArray();
        return TryAddChain(start, true, mainPath) != null &&
               ChooseBranches(settings.Fights - mainFights).All(TryAddBranch);
    }

    private RoomPlan AddStart()
    {
        RoomPlan start = CreateRoom(RoomType.Start, RoomShape.Rectangle, size => new RectInt(-size.x / 2, -size.y / 2, size.x, size.y));
        start.IsOnMainPath = true;
        plan.Rooms.Add(start);
        return start;
    }

    // One to three branches. A fight in front of a reward makes the player earn it.
    private List<List<RoomType>> ChooseBranches(int extraFights)
    {
        List<List<RoomType>> branches = random.Next(4) == 0
            ? new List<List<RoomType>> { new List<RoomType> { RoomType.Treasure, RoomType.Blessing } }
            : new List<List<RoomType>> { new List<RoomType> { RoomType.Treasure }, new List<RoomType> { RoomType.Blessing } };

        for (int i = 0; i < extraFights; i++)
        {
            if (branches.Count < 3 && random.Next(3) == 0)
            {
                branches.Add(new List<RoomType> { RoomType.Fight });
            }
            else
            {
                branches[random.Next(branches.Count)].Insert(0, RoomType.Fight);
            }
        }

        return branches;
    }

    private bool TryAddBranch(List<RoomType> branch)
    {
        IEnumerable<RoomPlan> places = Shuffled(plan.Rooms.Where(room => room.IsOnMainPath && room.Type != RoomType.Exit));
        return places.Any(place => TryAddChain(place, false, branch.ToArray()) != null);
    }

    private RoomPlan TryAddChain(RoomPlan from, bool isMainPath, params RoomType[] types)
    {
        int roomsBefore = plan.Rooms.Count;
        int corridorsBefore = plan.Corridors.Count;
        RoomPlan last = from;
        foreach (RoomType type in types)
        {
            last = TryAddRoom(last, type);
            if (last == null)
            {
                plan.Rooms.RemoveRange(roomsBefore, plan.Rooms.Count - roomsBefore);
                plan.Corridors.RemoveRange(corridorsBefore, plan.Corridors.Count - corridorsBefore);
                return null;
            }

            last.IsOnMainPath = isMainPath;
        }

        return last;
    }

    private RoomPlan TryAddRoom(RoomPlan from, RoomType type)
    {
        foreach (Vector2Int direction in Shuffled(Directions))
        {
            RoomPlan room = AddRoom(from, type, direction, random.Next(MinCorridorLength, MaxCorridorLength + 1));
            if (room != null)
            {
                return room;
            }
        }

        return null;
    }

    /// <returns>Null if the room does not fit there.</returns>
    private RoomPlan AddRoom(RoomPlan from, RoomType type, Vector2Int direction, int corridorLength)
    {
        RoomPlan room = CreateRoom(type, ChooseShape(type, from), size => Next(from, direction, corridorLength, size));
        RectInt corridor = CorridorNextTo(from, direction, corridorLength);
        if (!Fits(room.Area, corridor, from))
        {
            return null;
        }

        room.Depth = from.Depth + 1;
        plan.Rooms.Add(room);
        plan.Corridors.Add(new CorridorPlan(from, room, corridor));
        return room;
    }

    private RoomPlan CreateRoom(RoomType type, RoomShape shape, System.Func<Vector2Int, RectInt> place)
    {
        return new RoomPlan(type, shape, place(RoomShapes.ChooseSize(shape, type, random)));
    }

    private RoomShape ChooseShape(RoomType type, RoomPlan from)
    {
        switch (type)
        {
            case RoomType.Boss:
                return RoomShape.BossArena;
            case RoomType.Blessing:
                return random.Next(2) == 0 ? RoomShape.Round : RoomShape.Rectangle;
            case RoomType.Fight:
                RoomShape[] shapes = FightShapes
                    .Where(shape => shape != from.Shape && (shape != RoomShape.WideArena || from.Depth + 1 >= WideArenaDepth))
                    .ToArray();
                return shapes[random.Next(shapes.Length)];
            default:
                return RoomShape.Rectangle;
        }
    }

    private bool Fits(RectInt room, RectInt corridor, RoomPlan from)
    {
        RectInt roomWithSpace = room.Grown(RoomDistance);
        RectInt corridorWithSpace = corridor.Grown(RoomDistance);
        return plan.Rooms.All(other => !roomWithSpace.Overlaps(other.Area) && (other == from || !corridorWithSpace.Overlaps(other.Area))) &&
               plan.Corridors.All(other => !roomWithSpace.Overlaps(other.Area) && !corridorWithSpace.Overlaps(other.Area));
    }

    // Ground, doors and obstacles are only added once the floor is complete.
    private FloorPlan Finish()
    {
        foreach (CorridorPlan corridor in plan.Corridors)
        {
            Vector2Int direction = DirectionOf(corridor);
            corridor.From.Doors.Add(new DoorPlan(direction, DoorAt(corridor.Area, -direction)));
            corridor.To.Doors.Add(new DoorPlan(-direction, DoorAt(corridor.Area, direction)));
        }

        foreach (RoomPlan room in plan.Rooms)
        {
            RoomShapes.AddGround(room, random);
            if (room.Type == RoomType.Fight)
            {
                RoomShapes.AddObstacles(room, settings.ObstacleSizes, settings.PillarSize, random);
            }
        }

        return plan;
    }

    private static Vector2Int DirectionOf(CorridorPlan corridor)
    {
        Vector2Int difference = corridor.To.Center - corridor.From.Center;
        return new Vector2Int(System.Math.Sign(difference.x), System.Math.Sign(difference.y));
    }

    /// <summary>The row of corridor cells at the given end.</summary>
    private static RectInt DoorAt(RectInt corridor, Vector2Int end)
    {
        if (end.x != 0)
        {
            return new RectInt(end.x > 0 ? corridor.xMax - 1 : corridor.xMin, corridor.yMin, 1, corridor.height);
        }

        return new RectInt(corridor.xMin, end.y > 0 ? corridor.yMax - 1 : corridor.yMin, corridor.width, 1);
    }

    private static RectInt CorridorNextTo(RoomPlan from, Vector2Int direction, int length)
    {
        return Next(from, direction, 0, direction.x != 0 ? new Vector2Int(length, CorridorWidth) : new Vector2Int(CorridorWidth, length));
    }

    // An area beside a room. Both have the same middle line.
    private static RectInt Next(RoomPlan from, Vector2Int direction, int distance, Vector2Int size)
    {
        Vector2Int position = from.Center - new Vector2Int(size.x / 2, size.y / 2);
        if (direction.x != 0)
        {
            position.x = direction.x > 0 ? from.Area.xMax + distance : from.Area.xMin - distance - size.x;
        }
        else
        {
            position.y = direction.y > 0 ? from.Area.yMax + distance : from.Area.yMin - distance - size.y;
        }

        return new RectInt(position, size);
    }

    private List<T> Shuffled<T>(IEnumerable<T> items)
    {
        List<T> list = items.ToList();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int other = random.Next(i + 1);
            (list[i], list[other]) = (list[other], list[i]);
        }

        return list;
    }
}
