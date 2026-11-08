using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FloorArtTests
{
    private static readonly Vector2[] CellProbes =
    {
        new Vector2(0.1f, 0.2f), new Vector2(0.8f, 0.1f), new Vector2(0.9f, 0.7f), new Vector2(0.3f, 0.9f)
    };

    private static FloorArtSO Load(string theme) =>
        AssetDatabase.LoadAssetAtPath<FloorArtSO>($"Assets/ScriptableObjects/FloorArt/{theme}.asset");

    [Test]
    public void ThemeHasASpriteForEveryWallPart([Values("Forest", "DarkFantasy")] string theme)
    {
        FloorArtSO art = Load(theme);
        foreach (WallPart part in Enum.GetValues(typeof(WallPart)))
        {
            Assert.IsNotEmpty(art.Wall(part), $"{part}");
            Assert.IsTrue(art.Wall(part).All(sprite => sprite != null && sprite.bounds.size.x == 1f && sprite.bounds.size.y == 1f), $"{part}");
        }
    }

    [Test]
    public void ThemeHasGroundObstaclesAndDoor([Values("Forest", "DarkFantasy")] string theme)
    {
        FloorArtSO art = Load(theme);
        Assert.IsTrue(art.Ground.Count > 0 && art.Ground.All(sprite => sprite != null));
        Assert.IsNotNull(art.Door);
        Assert.IsNotNull(art.ObstacleSprite(ObstaclePlan.Pillar));
        Vector2Int[] sizes = art.ObstacleSizes;
        Assert.IsNotEmpty(sizes);
        for (int kind = 0; kind < sizes.Length; kind++)
        {
            Assert.AreEqual((Vector2)sizes[kind], (Vector2)art.ObstacleSprite(kind).bounds.size);
        }
    }

    [Test]
    public void EveryObstacleHasAShadow([Values("Forest", "DarkFantasy")] string theme)
    {
        FloorArtSO art = Load(theme);
        foreach (int kind in Enumerable.Range(0, art.ObstacleSizes.Length).Append(ObstaclePlan.Pillar))
        {
            Assert.IsNotNull(art.ObstacleShadow(kind), $"Obstacle {kind}");
        }
    }

    [Test]
    public void DarkBackWalls_AreTwoCellsHigh()
    {
        PaintFloor("DarkFantasy", 3, (art, grid, painter) =>
        {
            int backWalls = 0;
            foreach (Vector2Int cell in grid.Bounds.allPositionsWithin)
            {
                Vector2Int above = cell + Vector2Int.up;
                if (grid[cell] == CellKind.Wall && WallParts.At(grid, cell) == WallPart.Top && !grid.IsInside(above))
                {
                    backWalls++;
                    CollectionAssert.Contains(art.UpperWall, SpriteAt(painter, above), $"{above}");
                }
            }

            Assert.Greater(backWalls, 0);
        });
    }

    [Test]
    public void DarkOutside_IsRockThatFades()
    {
        PaintFloor("DarkFantasy", 3, (art, grid, painter) =>
        {
            Tilemap ground = painter.transform.Find("Ground").GetComponent<Tilemap>();
            RectInt bounds = grid.Bounds;
            for (int x = bounds.xMin - 18; x < bounds.xMax + 18; x++)
            {
                for (int y = bounds.yMin - 10; y < bounds.yMax + 10; y++)
                {
                    Assert.IsNotNull(SpriteAt(painter, new Vector2Int(x, y)), $"({x}, {y})");
                }
            }

            Vector2Int side = Enumerable.Range(bounds.yMin, bounds.height)
                .Select(y => new Vector2Int(bounds.xMin, y))
                .First(cell => grid[cell] == CellKind.Wall);
            Assert.AreEqual(1f, ground.GetColor((Vector3Int)(side + Vector2Int.left)).a, 0.01f);
            Assert.Less(ground.GetColor((Vector3Int)(side + Vector2Int.left * 12)).a, 0.2f);
        });
    }

    [Test]
    public void CollidersMatchTheWalls([Values("Forest", "DarkFantasy")] string theme)
    {
        PaintFloor(theme, 3, (art, grid, painter) =>
        {
            foreach (Vector2Int cell in grid.Bounds.allPositionsWithin)
            {
                // The collider is made of several pieces. A point exactly between two of them hits none, so one miss is fine.
                int hits = CellProbes.Count(probe => painter.WallCollider.OverlapPoint(cell + probe));
                if (grid[cell] == CellKind.Wall)
                {
                    Assert.GreaterOrEqual(hits, CellProbes.Length - 1, $"{cell}");
                }
                else
                {
                    Assert.AreEqual(0, hits, $"{cell}");
                }
            }
        });
    }

    [Test]
    public void EveryPlannedObstacleIsPlaced([Values("Forest", "DarkFantasy")] string theme)
    {
        FloorPlan plan = PlanFor(Load(theme), 3);
        PaintFloor(theme, 3, (art, grid, painter) =>
            Assert.AreEqual(plan.Rooms.Sum(room => room.Obstacles.Count), painter.GetComponentsInChildren<BoxCollider2D>().Length));
    }

    private static FloorPlan PlanFor(FloorArtSO art, int seed) =>
        FloorPlanner.Plan(new FloorSettings { Fights = 4, ObstacleSizes = art.ObstacleSizes, PillarSize = art.PillarSize }, seed);

    private static void PaintFloor(string theme, int seed, Action<FloorArtSO, FloorGrid, FloorPainter> check)
    {
        FloorArtSO art = Load(theme);
        GameObject host = new GameObject("Painter", typeof(FloorPainter));
        try
        {
            FloorPlan plan = PlanFor(art, seed);
            FloorGrid grid = new FloorGrid(plan);
            FloorPainter painter = host.GetComponent<FloorPainter>();
            painter.Paint(plan, grid, art);
            check(art, grid, painter);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    private static Sprite SpriteAt(FloorPainter painter, Vector2Int cell)
    {
        // The last tilemap with a tile there is the one in front.
        return painter.GetComponentsInChildren<Tilemap>()
            .Where(map => map.HasTile((Vector3Int)cell))
            .OrderBy(map => map.GetComponent<TilemapRenderer>().sortingOrder)
            .Select(map => map.GetSprite((Vector3Int)cell))
            .LastOrDefault();
    }
}
