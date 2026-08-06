using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FloorGridTests
{
    private const int Seeds = 200;

    private static readonly Vector2Int[] Neighbours =
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right,
        new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    private static IEnumerable<FloorGrid> Grids()
    {
        FloorSettings settings = new FloorSettings { Fights = 5, ObstacleSizes = new[] { new Vector2Int(2, 2) } };
        for (int seed = 0; seed < Seeds; seed++)
        {
            yield return new FloorGrid(FloorPlanner.Plan(settings, seed));
        }
    }

    // One L-shaped room without corridors. The upper right part is cut out:
    //   ##
    //   ####
    private static FloorGrid SmallLShape()
    {
        FloorPlan plan = new FloorPlan(0);
        RoomPlan room = new RoomPlan(RoomType.Start, RoomShape.LShape, new RectInt(0, 0, 7, 7));
        foreach (Vector2Int cell in room.Area.allPositionsWithin)
        {
            if (cell.x < 4 || cell.y < 4)
            {
                room.Floor.Add(cell);
            }
        }

        plan.Rooms.Add(room);
        return new FloorGrid(plan);
    }

    [Test]
    public void GroundIsClosedIn()
    {
        foreach (FloorGrid grid in Grids())
        {
            foreach (Vector2Int cell in grid.Bounds.allPositionsWithin)
            {
                if (grid.IsInside(cell))
                {
                    Assert.IsFalse(Neighbours.Any(side => grid[cell + side] == CellKind.Outside), $"{cell}");
                }
            }
        }
    }

    [Test]
    public void NoWallHasGroundOnOppositeSides()
    {
        foreach (FloorGrid grid in Grids())
        {
            foreach (Vector2Int cell in grid.Bounds.allPositionsWithin)
            {
                if (grid[cell] == CellKind.Wall)
                {
                    Assert.IsFalse(grid.IsInside(cell + Vector2Int.up) && grid.IsInside(cell + Vector2Int.down), $"{cell}");
                    Assert.IsFalse(grid.IsInside(cell + Vector2Int.left) && grid.IsInside(cell + Vector2Int.right), $"{cell}");
                }
            }
        }
    }

    [TestCase(1, 7, WallPart.Top)]
    [TestCase(3, -1, WallPart.Bottom)]
    [TestCase(-1, 3, WallPart.Left)]
    [TestCase(7, 1, WallPart.Right)]
    [TestCase(-1, 7, WallPart.CornerTopLeft)]
    [TestCase(7, 4, WallPart.CornerTopRight)]
    [TestCase(-1, -1, WallPart.CornerBottomLeft)]
    [TestCase(7, -1, WallPart.CornerBottomRight)]
    [TestCase(4, 4, WallPart.BlockBottomLeft)]
    public void WallPartFitsItsPlace(int x, int y, WallPart expected)
    {
        FloorGrid grid = SmallLShape();
        Assert.AreEqual(CellKind.Wall, grid[new Vector2Int(x, y)]);
        Assert.AreEqual(expected, WallParts.At(grid, new Vector2Int(x, y)));
    }

    [Test]
    public void EveryWallPartIsUsedSomewhere()
    {
        HashSet<WallPart> used = new HashSet<WallPart>();
        foreach (FloorGrid grid in Grids().Take(20))
        {
            foreach (Vector2Int cell in grid.Bounds.allPositionsWithin)
            {
                if (grid[cell] == CellKind.Wall)
                {
                    used.Add(WallParts.At(grid, cell));
                }
            }
        }

        Assert.AreEqual(System.Enum.GetValues(typeof(WallPart)).Length, used.Count);
    }

    [Test]
    public void ClearLineStopsAtTheCutCorner()
    {
        FloorGrid grid = SmallLShape();
        Vector2 top = new Vector2(2f, 6f);
        Vector2 right = new Vector2(6f, 2f);
        Assert.IsFalse(grid.HasClearLine(top, right, 0.5f));
        Assert.IsTrue(grid.HasClearLine(top, new Vector2(2f, 2f), 0.5f));
        Assert.IsTrue(grid.HasClearLine(new Vector2(2f, 2f), right, 0.5f));
    }

    [Test]
    public void ABodyNeedsRoomOnAllSides()
    {
        FloorGrid grid = SmallLShape();
        Assert.IsTrue(grid.HasRoomFor(new Vector2(1.5f, 1.5f), 1f));
        Assert.IsFalse(grid.HasRoomFor(new Vector2(0.5f, 1.5f), 1f));
        Assert.IsFalse(grid.HasRoomFor(new Vector2(5.5f, 5.5f), 0.1f));
    }
}
