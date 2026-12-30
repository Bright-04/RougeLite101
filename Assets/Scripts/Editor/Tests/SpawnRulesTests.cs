using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class SpawnRulesTests
{
    private static RoomSpawnProfileSO LoadProfile(string profileName) =>
        AssetDatabase.LoadAssetAtPath<RoomSpawnProfileSO>($"Assets/ScriptableObjects/SpawnProfiles/{profileName}.asset");

    [TestCase(3)]
    [TestCase(5)]
    [TestCase(9)]
    public void EnemyCountFollowsTheDifficulty(int wanted)
    {
        RoomSpawnProfileSO profile = LoadProfile("Forest_Slimes");
        for (int seed = 0; seed < 50; seed++)
        {
            Assert.AreEqual(wanted, SpawnRules.ChooseEnemies(profile, _ => wanted, new System.Random(seed)).Count);
        }
    }

    [Test]
    public void EveryKindStaysWhileThereAreEnoughEnemies()
    {
        RoomSpawnProfileSO profile = LoadProfile("Forest_Slimes");
        for (int seed = 0; seed < 50; seed++)
        {
            Assert.AreEqual(3, SpawnRules.ChooseEnemies(profile, _ => 3, new System.Random(seed)).Distinct().Count());
        }
    }

    [Test]
    public void EnemiesAppearOnFreeGroundAwayFromThePlayer()
    {
        FloorSettings settings = new FloorSettings { Fights = 5, ObstacleSizes = new[] { new Vector2Int(2, 2), new Vector2Int(4, 3) } };
        for (int seed = 0; seed < 50; seed++)
        {
            FloorPlan plan = FloorPlanner.Plan(settings, seed);
            FloorGrid grid = new FloorGrid(plan);
            foreach (RoomPlan room in plan.Rooms.Where(room => room.Type == RoomType.Fight))
            {
                Vector2 player = FloorGrid.CenterOf(room.Center);
                Assert.IsTrue(SpawnRules.TryFindPlace(grid, room, player, 1f, new System.Random(seed), out Vector2 place));
                Assert.IsTrue(room.Floor.Contains(FloorGrid.CellAt(place)));
                Assert.IsTrue(grid.HasRoomFor(place, 1f));
                Assert.GreaterOrEqual(Vector2.Distance(place, player), SpawnRules.DistanceToPlayer);
            }
        }
    }

    [Test]
    public void BodySizeIsReadFromThePrefab()
    {
        GameObject slime = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Slime_Forest.prefab");
        Assert.AreEqual(0.71f, SpawnRules.BodyOf(slime).radius, 0.01f);
    }
}
