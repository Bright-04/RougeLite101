using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RouteMapTests
{
    private const float Radius = 0.9f;
    private const float Step = 0.2f;

    private static readonly FloorSettings Settings = new FloorSettings
    {
        Fights = 5,
        ObstacleSizes = new[] { new Vector2Int(2, 2), new Vector2Int(4, 3) }
    };

    // Walks like an enemy does. Returns the number of steps, or -1 if it did not arrive.
    private static int Walk(FloorGrid grid, RouteMap route, Vector2 from, Vector2 goal)
    {
        Vector2 position = from;
        for (int i = 0; i < 1000; i++)
        {
            if (Vector2.Distance(position, goal) <= 0.3f)
            {
                return i;
            }

            Vector2 point = goal;
            if (!grid.HasClearLine(position, goal, Radius))
            {
                Assert.IsTrue(route.TryGetNextPoint(position, Radius, out point), $"no way from {position} to {goal}");
            }

            position = Vector2.MoveTowards(position, point, Step);
            Assert.IsTrue(grid.HasRoomFor(position, 0.45f), $"in a wall at {position}, from {from} to {goal}");
        }

        return -1;
    }

    [Test]
    public void RouteReachesThePlayerFromEverywhereInTheRoom()
    {
        for (int seed = 0; seed < 25; seed++)
        {
            FloorPlan plan = FloorPlanner.Plan(Settings, seed);
            FloorGrid grid = new FloorGrid(plan);
            RouteMap route = new RouteMap(grid);
            foreach (RoomPlan room in plan.Rooms.Where(room => room.Type == RoomType.Fight))
            {
                System.Random random = new System.Random(seed);
                List<Vector2> places = room.Floor.Select(FloorGrid.CenterOf).Where(point => grid.HasRoomFor(point, Radius)).ToList();
                Vector2 player = places[random.Next(places.Count)];
                route.SetGoal(FloorGrid.CellAt(player));
                foreach (Vector2 start in places.Where((_, i) => i % 9 == 0))
                {
                    Assert.GreaterOrEqual(Walk(grid, route, start, player), 0, $"seed {seed}, {room.Shape}: stuck from {start} to {player}");
                }
            }
        }
    }

    [Test]
    public void RouteFollowsThePlayer()
    {
        FloorPlan plan = FloorPlanner.Plan(Settings, 1);
        FloorGrid grid = new FloorGrid(plan);
        RouteMap route = new RouteMap(grid);
        Vector2 start = FloorGrid.CenterOf(plan.Start.Center);
        foreach (RoomPlan room in plan.Rooms.Where(room => room.Depth == 1))
        {
            Vector2 goal = FloorGrid.CenterOf(room.Area.min + (room.Center - room.Area.min));
            if (grid.HasRoomFor(goal, Radius))
            {
                route.SetGoal(FloorGrid.CellAt(goal));
                Assert.GreaterOrEqual(Walk(grid, route, start, goal), 0);
            }
        }
    }

    [Test]
    public void ThereIsNoWayFromInsideAWall()
    {
        FloorPlan plan = FloorPlanner.Plan(Settings, 1);
        RouteMap route = new RouteMap(new FloorGrid(plan));
        route.SetGoal(plan.Start.Center);
        Assert.IsFalse(route.TryGetNextPoint(new Vector2(plan.Start.Area.xMin - 0.5f, plan.Start.Area.yMin - 0.5f), Radius, out _));
    }
}
