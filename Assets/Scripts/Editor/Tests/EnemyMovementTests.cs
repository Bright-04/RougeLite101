using System.Linq;
using NUnit.Framework;
using RougeLite.Combat.Damage;
using UnityEditor;
using UnityEngine;

public class EnemyMovementTests
{
    private static readonly string[] Walkers =
    {
        "Slime", "Bat", "Enemies/Slime_Forest", "Enemies/Slime_Ice", "Enemies/Slime_Magma",
        "Enemies/Skeleton Archer", "Enemies/SkeletonMage", "Enemies/TribalArcher", "Enemies/TribalMage"
    };

    [TearDown]
    public void RemoveFloor()
    {
        FloorNavigation.Current = null;
    }

    [TestCaseSource(nameof(Walkers))]
    public void Walker_FitsBetweenObstacles(string prefabName)
    {
        GameObject prefab = Load(prefabName);
        Collider2D[] solid = prefab.GetComponentsInChildren<Collider2D>().Where(body => !body.isTrigger).ToArray();

        Assert.IsNotNull(prefab.GetComponent<EnemyMover>());
        Assert.AreEqual(1, solid.Length, "solid bodies");
        Assert.Less(SpawnRules.BodyOf(prefab).radius * 2f, RoomShapes.ObstacleDistance);
        Assert.AreEqual(0, GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(prefab));
    }

    [TestCaseSource(nameof(Walkers))]
    public void Walker_CanBeHitAndPassesOtherEnemies(string prefabName)
    {
        GameObject prefab = Load(prefabName);
        int enemyLayer = LayerMask.NameToLayer("Enemy");

        Assert.IsTrue(prefab.GetComponents<Collider2D>().Any() && prefab.TryGetComponent(out IDamageable _), "hit area next to the health");
        Assert.IsTrue(prefab.GetComponentsInChildren<Collider2D>().All(body => body.gameObject.layer == enemyLayer), "layer");
    }

    [Test]
    public void NearestFreePlace_KeepsABigBodyOutOfTheWalls()
    {
        FloorPlan plan = FloorPlanner.Plan(new FloorSettings { IsBossFloor = true }, 3);
        FloorGrid grid = new FloorGrid(plan);
        FloorNavigation.Current = new FloorNavigation(grid);
        RoomPlan arena = plan.Rooms.Single(room => room.Type == RoomType.Boss);

        Vector2 last = Vector2.zero;
        for (float x = arena.Area.xMin; x <= arena.Area.xMax; x += 0.1f)
        {
            Vector2 place = FloorNavigation.NearestFreePlace(new Vector2(x, arena.Area.yMin), 2.15f);
            Assert.IsTrue(grid.HasRoomFor(place, 2.1f), $"in a wall at {place}");
            Assert.IsTrue(x < arena.Area.xMin + 0.05f || Vector2.Distance(last, place) < 0.6f, $"jumps from {last} to {place}");
            last = place;
        }
    }

    private static GameObject Load(string prefabName)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{prefabName}.prefab");
    }
}
