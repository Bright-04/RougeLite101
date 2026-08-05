using System.Collections.Generic;
using UnityEngine;

public enum RoomShape
{
    Rectangle,
    LShape,
    Cross,
    Round,
    PillarHall,
    WideArena,
    BossArena
}

/// <summary>What a floor should contain.</summary>
public class FloorSettings
{
    public int Fights = 3;
    public bool IsBossFloor;

    /// <summary>Sizes of the theme's obstacles in cells. The index is the obstacle's kind.</summary>
    public Vector2Int[] ObstacleSizes = new Vector2Int[0];

    public Vector2Int PillarSize = new Vector2Int(2, 2);
}

/// <summary>Where every room, corridor, door and obstacle of a floor is. One cell is one unit.</summary>
public class FloorPlan
{
    public FloorPlan(int seed)
    {
        Seed = seed;
    }

    public int Seed { get; }
    public List<RoomPlan> Rooms { get; } = new List<RoomPlan>();
    public List<CorridorPlan> Corridors { get; } = new List<CorridorPlan>();
    public RoomPlan Start => Rooms[0];
}

public class RoomPlan
{
    public RoomPlan(RoomType type, RoomShape shape, RectInt area)
    {
        Type = type;
        Shape = shape;
        Area = area;
    }

    public RoomType Type { get; }
    public RoomShape Shape { get; }

    /// <summary>The rectangle around the room's ground. Its width and height are odd.</summary>
    public RectInt Area { get; }

    /// <summary>Number of rooms between this room and the start.</summary>
    public int Depth { get; set; }

    public bool IsOnMainPath { get; set; }

    /// <summary>All ground cells, including those under obstacles.</summary>
    public HashSet<Vector2Int> Floor { get; } = new HashSet<Vector2Int>();

    public List<ObstaclePlan> Obstacles { get; } = new List<ObstaclePlan>();
    public List<DoorPlan> Doors { get; } = new List<DoorPlan>();

    public Vector2Int Center => new Vector2Int(Area.x + Area.width / 2, Area.y + Area.height / 2);
    public bool IsFight => Type == RoomType.Fight || Type == RoomType.Boss;
}

/// <summary>A door is the row of corridor cells next to its room.</summary>
public class DoorPlan
{
    public DoorPlan(Vector2Int side, RectInt area)
    {
        Side = side;
        Area = area;
    }

    /// <summary>Points from the room to the corridor.</summary>
    public Vector2Int Side { get; }

    public RectInt Area { get; }
}

public class CorridorPlan
{
    public CorridorPlan(RoomPlan from, RoomPlan to, RectInt area)
    {
        From = from;
        To = to;
        Area = area;
    }

    public RoomPlan From { get; }
    public RoomPlan To { get; }
    public RectInt Area { get; }
}

public readonly struct ObstaclePlan
{
    /// <summary>Kind of a pillar. Other kinds are an index into the theme's obstacles.</summary>
    public const int Pillar = -1;

    public ObstaclePlan(int kind, RectInt area)
    {
        Kind = kind;
        Area = area;
    }

    public int Kind { get; }
    public RectInt Area { get; }
}
