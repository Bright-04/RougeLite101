using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class ThemeTests
{
    [TestCase("Forest")]
    [TestCase("DarkFantasy")]
    public void EveryThemeCanFillEveryRoom(string themeName)
    {
        ThemeSO theme = AssetDatabase.LoadAssetAtPath<ThemeSO>($"Assets/ScriptableObjects/Themes/{themeName}.asset");

        Assert.IsTrue(theme.enemyGroups.Any(group => group.firstFloor == 1 && group.firstDepth == 1), "enemies for the first fight");
        Assert.IsNotEmpty(theme.treasures);
        Assert.IsNotEmpty(theme.blessings);
        Assert.IsFalse(theme.treasures.Concat(theme.blessings).Append(theme.exit).Any(prefab => prefab == null), "missing room contents");

        RoomSpawnProfileSO[] profiles = theme.enemyGroups.Select(group => group.enemies).Concat(theme.bosses).ToArray();
        foreach (RoomSpawnProfileSO profile in profiles)
        {
            Assert.IsNotNull(profile);
            Assert.IsNotEmpty(profile.entries, profile.name);
            Assert.IsFalse(profile.entries.Any(entry => entry.prefab == null), $"{profile.name}: missing enemy");
        }
    }

    [TestCase("Forest")]
    [TestCase("DarkFantasy")]
    public void EveryEnemyFitsIntoEveryRoom(string themeName)
    {
        ThemeSO theme = AssetDatabase.LoadAssetAtPath<ThemeSO>($"Assets/ScriptableObjects/Themes/{themeName}.asset");
        float widest = theme.enemyGroups
            .SelectMany(group => group.enemies.entries)
            .Max(entry => SpawnRules.BodyOf(entry.prefab).radius);

        FloorSettings settings = new FloorSettings
        {
            Fights = theme.fightsPerFloor.Max(),
            ObstacleSizes = theme.art.ObstacleSizes,
            PillarSize = theme.art.PillarSize
        };
        for (int seed = 0; seed < 20; seed++)
        {
            FloorPlan plan = FloorPlanner.Plan(settings, seed);
            FloorGrid grid = new FloorGrid(plan);
            foreach (RoomPlan room in plan.Rooms.Where(room => room.Type == RoomType.Fight))
            {
                Vector2 player = FloorGrid.CenterOf(Vector2Int.FloorToInt(room.Doors[0].Area.center));
                Assert.IsTrue(
                    SpawnRules.TryFindPlace(grid, room, player, widest, new System.Random(seed), out Vector2 place),
                    $"seed {seed}, {room.Shape}");
                Assert.GreaterOrEqual(Vector2.Distance(place, player), SpawnRules.DistanceToPlayer, $"seed {seed}, {room.Shape}");
            }
        }
    }
}
