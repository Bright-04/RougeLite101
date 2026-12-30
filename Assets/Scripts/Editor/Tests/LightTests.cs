using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class LightTests
{
    // As soon as one light shines in a scene without a global light, everything out of its reach is black.
    [TestCase("GameHome")]
    [TestCase("Dungeon")]
    public void SceneHasOneWhiteGlobalLight(string sceneName)
    {
        Scene scene = EditorSceneManager.OpenPreviewScene($"Assets/Scenes/{sceneName}.unity");
        try
        {
            Light2D[] lights = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Light2D>())
                .Where(light => light.lightType == Light2D.LightType.Global)
                .ToArray();
            Assert.AreEqual(1, lights.Length);
            Assert.AreEqual(Color.white, lights[0].color);
            Assert.AreEqual(1f, lights[0].intensity);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    [Test]
    public void GroundIsCalmButNotBlack([Values("Forest", "DarkFantasy")] string theme)
    {
        FloorArtSO art = Load(theme);
        Assert.That(art.GroundTint.grayscale, Is.InRange(0.6f, 0.9f));
        Assert.Greater(art.PlayerLamp.intensity, 0f);
        Assert.Greater(art.PlayerLamp.radius, 0f);
    }

    [Test]
    public void PainterTintsEveryMap([Values("Forest", "DarkFantasy")] string theme)
    {
        FloorArtSO art = Load(theme);
        GameObject host = new GameObject("Painter", typeof(FloorPainter));
        try
        {
            FloorPlan plan = FloorPlanner.Plan(new FloorSettings { Fights = 2, ObstacleSizes = art.ObstacleSizes, PillarSize = art.PillarSize }, 3);
            host.GetComponent<FloorPainter>().Paint(plan, new FloorGrid(plan), art);
            foreach (Tilemap map in host.GetComponentsInChildren<Tilemap>())
            {
                Assert.AreEqual(art.GroundTint, map.color, map.name);
            }
        }
        finally
        {
            Object.DestroyImmediate(host);
        }
    }

    [TestCase("Fireball")]
    [TestCase("Lightning")]
    [TestCase("Projectiles/BatFireball")]
    [TestCase("Projectiles/EnergBall")]
    [TestCase("Projectiles/FireStorm")]
    [TestCase("Rooms/Portal")]
    [TestCase("Construction/Pantheons/Lust")]
    [TestCase("Construction/Pantheons/War")]
    public void PrefabGlows(string path)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{path}.prefab");
        Light2D[] lights = prefab.GetComponentsInChildren<Light2D>(true);
        Assert.AreEqual(1, lights.Length);
        Assert.AreEqual(Light2D.LightType.Point, lights[0].lightType);
        CollectionAssert.AreEquivalent(SortingLayer.layers.Select(layer => layer.id), lights[0].targetSortingLayers);
    }

    [Test]
    public void TorchesHangApartOnStraightBackWalls()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            FloorPlan plan = FloorPlanner.Plan(new FloorSettings { Fights = 4 }, seed);
            FloorGrid grid = new FloorGrid(plan);
            Vector2Int[] spots = TorchSpots.Find(grid).ToArray();

            Assert.Greater(spots.Length, plan.Rooms.Count / 2, $"seed {seed}");
            foreach (Vector2Int spot in spots)
            {
                foreach (Vector2Int cell in new[] { spot + Vector2Int.left, spot, spot + Vector2Int.right })
                {
                    Assert.AreEqual(CellKind.Wall, grid[cell], $"seed {seed}, {cell}");
                    Assert.AreEqual(WallPart.Top, WallParts.At(grid, cell), $"seed {seed}, {cell}");
                }

                Assert.IsFalse(spots.Any(other => other.y == spot.y && other.x > spot.x && other.x - spot.x < 4), $"seed {seed}, {spot}");
            }
        }
    }

    [Test]
    public void OnlyTheDarkThemeHasTorches()
    {
        Assert.IsNull(Load("Forest").Torch);
        Assert.IsNotNull(Load("DarkFantasy").Torch);
        Assert.Greater(Load("DarkFantasy").TorchLamp.intensity, 0f);
    }

    [Test]
    public void AirHasFewSpecks([Values("Forest", "DarkFantasy")] string theme)
    {
        Assert.That(Load(theme).FloatingSpecks.perSecond, Is.InRange(1f, 8f));
    }

    private static FloorArtSO Load(string theme) =>
        AssetDatabase.LoadAssetAtPath<FloorArtSO>($"Assets/ScriptableObjects/FloorArt/{theme}.asset");
}
