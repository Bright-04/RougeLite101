using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FloorPlannerTests
{
    private const int Seeds = 500;

    private static FloorSettings NormalFloor(int fights) => new FloorSettings
    {
        Fights = fights,
        ObstacleSizes = new[] { new Vector2Int(2, 2), new Vector2Int(3, 2) },
        PillarSize = new Vector2Int(2, 2),
    };

    private static readonly FloorSettings BossFloor = new FloorSettings { IsBossFloor = true };

    private static void ForEachFloor(int fights, Action<FloorPlan> check)
    {
        FloorSettings settings = fights > 0 ? NormalFloor(fights) : BossFloor;
        for (int seed = 0; seed < Seeds; seed++)
        {
            check(FloorPlanner.Plan(settings, seed));
        }
    }

    private static string Describe(FloorPlan plan) =>
        string.Join(" ", plan.Rooms.Select(room => $"{room.Type}/{room.Shape}{room.Area}{room.Obstacles.Count}"));

    [Test]
    public void RoomsDoNotTouch([Values(0, 3, 4, 5)] int fights)
    {
        ForEachFloor(fights, plan =>
        {
            for (int i = 0; i < plan.Rooms.Count; i++)
            {
                for (int j = i + 1; j < plan.Rooms.Count; j++)
                {
                    RectInt a = plan.Rooms[i].Area;
                    RectInt wide = new RectInt(a.x - 3, a.y - 3, a.width + 6, a.height + 6);
                    Assert.IsFalse(wide.Overlaps(plan.Rooms[j].Area), $"seed {plan.Seed}: {plan.Rooms[i].Type} and {plan.Rooms[j].Type}");
                }
            }
        });
    }

    [Test]
    public void EveryRoomIsReachable([Values(0, 3, 4, 5)] int fights)
    {
        ForEachFloor(fights, plan =>
        {
            HashSet<Vector2Int> ground = new HashSet<Vector2Int>(plan.Rooms.SelectMany(room => room.Floor));
            foreach (CorridorPlan corridor in plan.Corridors)
            {
                foreach (Vector2Int cell in corridor.Area.allPositionsWithin)
                {
                    Assert.IsTrue(ground.Add(cell), $"seed {plan.Seed}: a corridor runs through a room");
                }
            }

            Assert.AreEqual(ground.Count, TestCells.Reachable(ground, plan.Start.Center).Count, $"seed {plan.Seed}");
        });
    }

    [Test]
    public void HasOneOfEachSpecialRoom([Values(3, 4, 5)] int fights)
    {
        ForEachFloor(fights, plan =>
        {
            foreach (RoomType type in new[] { RoomType.Start, RoomType.Exit, RoomType.Treasure, RoomType.Blessing })
            {
                Assert.AreEqual(1, plan.Rooms.Count(room => room.Type == type), $"seed {plan.Seed}: {type}");
            }
        });
    }

    [Test]
    public void HasTheRightNumberOfFights([Values(3, 4, 5)] int fights)
    {
        ForEachFloor(fights, plan => Assert.AreEqual(fights, plan.Rooms.Count(room => room.Type == RoomType.Fight), $"seed {plan.Seed}"));
    }

    [Test]
    public void AtLeastThreeFightsBeforeTheExit([Values(3, 4, 5)] int fights)
    {
        ForEachFloor(fights, plan =>
        {
            Assert.GreaterOrEqual(plan.Rooms.Count(room => room.IsOnMainPath && room.Type == RoomType.Fight), 3, $"seed {plan.Seed}");
            Assert.GreaterOrEqual(plan.Rooms.Single(room => room.Type == RoomType.Exit).Depth, 4, $"seed {plan.Seed}");
        });
    }

    [Test]
    public void TreasureAndBlessingAreOnSideBranches([Values(3, 4, 5)] int fights)
    {
        ForEachFloor(fights, plan =>
            Assert.IsFalse(plan.Rooms.Any(room => room.IsOnMainPath && (room.Type == RoomType.Treasure || room.Type == RoomType.Blessing)), $"seed {plan.Seed}"));
    }

    [Test]
    public void FightsInARowDifferInShape([Values(3, 4, 5)] int fights)
    {
        ForEachFloor(fights, plan =>
        {
            foreach (CorridorPlan corridor in plan.Corridors.Where(c => c.From.Type == RoomType.Fight && c.To.Type == RoomType.Fight))
            {
                Assert.AreNotEqual(corridor.From.Shape, corridor.To.Shape, $"seed {plan.Seed}");
            }
        });
    }

    [Test]
    public void BossFloorLeadsFromStartOverBossToExit()
    {
        ForEachFloor(0, plan => CollectionAssert.AreEqual(
            new[] { RoomType.Start, RoomType.Boss, RoomType.Exit },
            plan.Rooms.OrderBy(room => room.Depth).Select(room => room.Type)));
    }

    [Test]
    public void SameSeedGivesTheSameFloor()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            Assert.AreEqual(Describe(FloorPlanner.Plan(NormalFloor(4), seed)), Describe(FloorPlanner.Plan(NormalFloor(4), seed)));
        }
    }

    [Test]
    public void DifferentSeedsGiveDifferentFloors()
    {
        HashSet<string> floors = new HashSet<string>();
        ForEachFloor(4, plan => floors.Add(Describe(plan)));
        Assert.AreEqual(Seeds, floors.Count);
    }

    [Test]
    public void StraightLineAlwaysWorks([Values(3, 4, 5)] int fights)
    {
        for (int seed = 0; seed < 50; seed++)
        {
            FloorPlan plan = FloorPlanner.PlanStraightLine(NormalFloor(fights), seed);
            Assert.AreEqual(fights + 4, plan.Rooms.Count);
            Assert.AreEqual(1, plan.Rooms.Select(room => room.Center.y).Distinct().Count());
        }
    }
}
