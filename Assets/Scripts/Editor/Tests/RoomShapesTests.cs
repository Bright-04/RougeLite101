using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RoomShapesTests
{
    private const int Seeds = 50;

    private static readonly Vector2Int[] ObstacleSizes = { new Vector2Int(2, 2), new Vector2Int(3, 2) };
    private static readonly Vector2Int[] Sides = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    private static IEnumerable<RoomPlan> Rooms(RoomShape shape)
    {
        for (int seed = 0; seed < Seeds; seed++)
        {
            System.Random random = new System.Random(seed);
            Vector2Int size = RoomShapes.ChooseSize(shape, RoomType.Fight, random);
            RoomPlan room = new RoomPlan(RoomType.Fight, shape, new RectInt(10, -7, size.x, size.y));
            RoomShapes.AddGround(room, random);
            RoomShapes.AddObstacles(room, ObstacleSizes, new Vector2Int(2, 2), random);
            yield return room;
        }
    }

    // The five cells just inside the middle of a side, where a corridor can arrive.
    private static IEnumerable<Vector2Int> Entrance(RoomPlan room, Vector2Int side)
    {
        Vector2Int along = new Vector2Int(side.y, side.x);
        Vector2Int middle = room.Center + new Vector2Int(side.x * (room.Area.width / 2), side.y * (room.Area.height / 2));
        return Enumerable.Range(-2, 5).Select(i => middle + along * i);
    }

    private static HashSet<Vector2Int> Free(RoomPlan room)
    {
        HashSet<Vector2Int> free = new HashSet<Vector2Int>(room.Floor);
        foreach (ObstaclePlan obstacle in room.Obstacles)
        {
            foreach (Vector2Int cell in obstacle.Area.allPositionsWithin)
            {
                free.Remove(cell);
            }
        }

        return free;
    }

    [Test]
    public void GroundIsConnectedAndInsideTheArea([Values] RoomShape shape)
    {
        foreach (RoomPlan room in Rooms(shape))
        {
            Assert.IsTrue(room.Floor.All(cell => room.Area.Contains(cell)));
            Assert.AreEqual(room.Floor.Count, TestCells.Reachable(room.Floor, room.Center).Count);
        }
    }

    [Test]
    public void EverySideCanHaveACorridor([Values] RoomShape shape)
    {
        foreach (RoomPlan room in Rooms(shape))
        {
            foreach (Vector2Int side in Sides)
            {
                Assert.IsTrue(Entrance(room, side).All(room.Floor.Contains), $"{side}");
            }
        }
    }

    [Test]
    public void ObstaclesHaveThreeFreeCellsAround([Values] RoomShape shape)
    {
        foreach (RoomPlan room in Rooms(shape))
        {
            HashSet<Vector2Int> free = Free(room);
            foreach (ObstaclePlan obstacle in room.Obstacles)
            {
                RectInt a = obstacle.Area;
                foreach (Vector2Int cell in new RectInt(a.x - 3, a.y - 3, a.width + 6, a.height + 6).allPositionsWithin)
                {
                    Assert.IsTrue(a.Contains(cell) || free.Contains(cell), $"obstacle {a}, cell {cell}");
                }
            }
        }
    }

    [Test]
    public void ABodyTwoCellsWideReachesEverySide([Values] RoomShape shape)
    {
        foreach (RoomPlan room in Rooms(shape))
        {
            HashSet<Vector2Int> free = Free(room);
            HashSet<Vector2Int> wide = new HashSet<Vector2Int>(free.Where(cell =>
                free.Contains(cell + Vector2Int.right) && free.Contains(cell + Vector2Int.up) && free.Contains(cell + Vector2Int.one)));
            HashSet<Vector2Int> reached = TestCells.Reachable(wide, wide.First());
            Assert.AreEqual(wide.Count, reached.Count);

            // Each place in "reached" is the lower left cell of the four cells under the body.
            Vector2Int[] body = { Vector2Int.zero, Vector2Int.right, Vector2Int.up, Vector2Int.one };
            HashSet<Vector2Int> covered = new HashSet<Vector2Int>(reached.SelectMany(place => body.Select(cell => place + cell)));
            foreach (Vector2Int side in Sides)
            {
                Assert.IsTrue(Entrance(room, side).Any(covered.Contains), $"{side}");
            }
        }
    }

    [Test]
    public void FightRoomsHaveObstacles([Values(RoomShape.Rectangle, RoomShape.LShape, RoomShape.Cross, RoomShape.Round, RoomShape.PillarHall, RoomShape.WideArena)] RoomShape shape)
    {
        Assert.Greater(Rooms(shape).Count(room => room.Obstacles.Count > 0), Seeds * 9 / 10);
    }
}
