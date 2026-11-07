using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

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
    public void CollidersMatchTheWalls([Values("Forest", "DarkFantasy")] string theme)
    {
        FloorArtSO art = Load(theme);
        GameObject host = new GameObject("Painter", typeof(FloorPainter));
        try
        {
            FloorPlan plan = FloorPlanner.Plan(new FloorSettings { Fights = 4, ObstacleSizes = art.ObstacleSizes, PillarSize = art.PillarSize }, 3);
            FloorGrid grid = new FloorGrid(plan);
            FloorPainter painter = host.GetComponent<FloorPainter>();
            painter.Paint(plan, grid, art);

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

            Assert.AreEqual(plan.Rooms.Sum(room => room.Obstacles.Count), host.GetComponentsInChildren<BoxCollider2D>().Length);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }
}
