using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyGrowthTests
{
    private const int BossDistance = 5;

    private static EnemyGrowthSO Growth =>
        AssetDatabase.LoadAssetAtPath<EnemyGrowthSO>("Assets/ScriptableObjects/EnemyGrowth.asset");

    [TestCase(1, 32, 6f)]
    [TestCase(8, 147, 9.36f)]
    [TestCase(13, 285, 11.76f)]
    public void Slime_IsStrongerOnLaterFloors(int floor, int health, float damage)
    {
        DdaRuntimeModifiers modifiers = new DdaRuntimeModifiers().OnFloor(Growth.On(floor));

        Assert.AreEqual(health, Mathf.RoundToInt(modifiers.ScaleHealth(32f, false)));
        Assert.AreEqual(damage, modifiers.ScaleDamage(6f, false), 0.01f);
    }

    [TestCase("SlimeKing", 5, 1200, 30f)]
    [TestCase("Bnny", 10, 2400, 36f)]
    [TestCase("Bnny", 15, 4000, 42f)]
    public void Boss_IsStrongerOnLaterFloors(string boss, int floor, int health, float damage)
    {
        int prefabHealth = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Boss/{boss}.prefab").GetComponent<BossHealth>().MaxHealth;
        DdaRuntimeModifiers modifiers = new DdaRuntimeModifiers().OnFloor(Growth.On(floor));

        Assert.AreEqual(health, Mathf.RoundToInt(modifiers.ScaleHealth(prefabHealth, true)));
        Assert.AreEqual(damage, modifiers.ScaleDamage(30f, true), 0.01f);
    }

    [Test]
    public void EnemiesNeverGetWeaker()
    {
        int[] floors = Enumerable.Range(1, Growth.Floors.Count).ToArray();
        foreach (int[] kind in new[] { floors.Where(floor => floor % BossDistance != 0).ToArray(), floors.Where(floor => floor % BossDistance == 0).ToArray() })
        {
            for (int i = 1; i < kind.Length; i++)
            {
                Assert.Greater(Growth.On(kind[i]).health, Growth.On(kind[i - 1]).health, $"health on floor {kind[i]}");
                Assert.Greater(Growth.On(kind[i]).damage, Growth.On(kind[i - 1]).damage, $"damage on floor {kind[i]}");
            }
        }
    }

    [Test]
    public void FloorAndDifficulty_WorkTogether()
    {
        AIDirector director = new AIDirector();
        director.BeginFloor(new EnemyStrength(2f, 1.2f));
        Assert.AreEqual(200f, director.Modifiers.ScaleHealth(100f, false), 0.01f);

        director.Judge(new RoomRecord { PlayerMaxHealth = 100f, PlayerHealth = 100f, Kills = 4, Seconds = 20f });

        Assert.AreEqual(DdaProfileType.Challenge, director.Profile.Type);
        Assert.AreEqual(300f, director.Modifiers.ScaleHealth(100f, false), 0.01f);
        Assert.AreEqual(18f, director.Modifiers.ScaleDamage(10f, false), 0.01f);
        Assert.AreEqual(250f, director.Modifiers.ScaleHealth(100f, true), 0.01f, "the difficulty changes bosses less, the floor fully");
    }

    [Test]
    public void Dungeon_KnowsTheStrengthOfEveryFloor()
    {
        Scene scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Dungeon.unity");
        try
        {
            DungeonManager dungeon = scene.GetRootGameObjects().Select(root => root.GetComponentInChildren<DungeonManager>(true)).Single(found => found != null);
            Assert.AreEqual(Growth, new SerializedObject(dungeon).FindProperty("enemyGrowth").objectReferenceValue);
            Assert.AreEqual(BossDistance, dungeon.bossEveryXFloor);
            Assert.AreEqual(dungeon.maxFloor, Growth.Floors.Count);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }
}
