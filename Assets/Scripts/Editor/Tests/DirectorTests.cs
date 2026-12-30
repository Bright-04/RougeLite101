using System.Globalization;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DirectorTests
{
    [Test]
    public void PerfectRoom_Scores100()
    {
        Assert.AreEqual(100f, DdaScoreCalculator.Calculate(Room(hpEnd: 100f, damageTaken: 0f, hits: 0)), 0.01f);
    }

    [Test]
    public void LosingAnEighthOfHealth_IsNotTheWorstDamageRating()
    {
        float small = DdaScoreCalculator.Calculate(Room(hpEnd: 100f, damageTaken: 12.5f, hits: 0));
        float large = DdaScoreCalculator.Calculate(Room(hpEnd: 100f, damageTaken: 60f, hits: 0));

        Assert.AreEqual(95f, small, 0.01f);
        Assert.AreEqual(76f, large, 0.01f);
    }

    [Test]
    public void TwoHits_AreNotTheWorstHitRating()
    {
        float two = DdaScoreCalculator.Calculate(Room(hpEnd: 100f, damageTaken: 0f, hits: 2));
        float six = DdaScoreCalculator.Calculate(Room(hpEnd: 100f, damageTaken: 0f, hits: 6));

        Assert.AreEqual(93.33f, two, 0.01f);
        Assert.AreEqual(80f, six, 0.01f);
    }

    [TestCase(100f, 0f, 0, DdaProfileType.Challenge)]
    [TestCase(65f, 35f, 4, DdaProfileType.Balanced)]
    [TestCase(20f, 30f, 3, DdaProfileType.Assist)]
    [TestCase(45f, 55f, 5, DdaProfileType.Assist)]
    public void RoomResult_ChoosesTheDifficulty(float hpEnd, float damageTaken, int hits, DdaProfileType expected)
    {
        AIDirector director = new AIDirector();

        director.Judge(Room(hpEnd, damageTaken, hits));

        Assert.AreEqual(expected, director.Profile.Type);
    }

    [Test]
    public void Challenge_StaysUntilTheScoreDropsClearly()
    {
        AIDirector director = new AIDirector();
        RoomRecord middle = Room(hpEnd: 55f, damageTaken: 35f, hits: 4);
        Assert.That(DdaScoreCalculator.Calculate(middle), Is.InRange(55f, 65f));

        director.Judge(middle);
        Assert.AreEqual(DdaProfileType.Balanced, director.Profile.Type);

        director.Judge(Room(hpEnd: 100f, damageTaken: 0f, hits: 0));
        director.Judge(middle);
        Assert.AreEqual(DdaProfileType.Challenge, director.Profile.Type);
        Assert.AreEqual(3, director.Decisions.Count);
    }

    [Test]
    public void Fight_CountsHitsAndKills_OnlyInsideARoom()
    {
        AIDirector director = new AIDirector();
        director.RecordDamageTaken(10f);
        director.RecordKill();
        director.BeginRoom("Room", false, null);

        director.RecordDamageTaken(10f);
        director.RecordDamageTaken(5f);
        director.RecordKill();

        Assert.AreEqual(15f, director.Room.DamageTaken);
        Assert.AreEqual(2, director.Room.HitsTaken);
        Assert.AreEqual(1, director.Room.Kills);
    }

    [TestCase(1.5f, 4, false, 6)]
    [TestCase(0.5f, 1, false, 1)]
    [TestCase(1.5f, 0, false, 0)]
    [TestCase(1.5f, 1, true, 1)]
    public void EnemyCount_FollowsTheDifficulty(float spawn, int count, bool isBossRoom, int expected)
    {
        Assert.AreEqual(expected, new DdaRuntimeModifiers(spawn: spawn).ScaleEnemyCount(count, isBossRoom));
    }

    [Test]
    public void Csv_KeepsItsColumns_WhereNumbersAreWrittenWithACommaInside()
    {
        CultureInfo before = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("vi-VN");
            Assert.AreEqual("1.50,62.25,50.00", DdaCsv.Graph(new[] { new DdaGraphPoint(1.5f, 62.25f, 50f) }).Last());
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = before;
        }
    }

    [Test]
    public void DifficultyPanel_IsNotDestroyed_WhenTheRunStartsInTheHub()
    {
        Scene scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Dungeon.unity");
        try
        {
            GameObject[] roots = scene.GetRootGameObjects();
            GameObject panelRoot = roots.Single(root => root.GetComponentInChildren<DdaDebugVisualizer>(true) != null);
            SerializedProperty destroyed = new SerializedObject(roots
                .Select(root => root.GetComponentInChildren<GameManager>(true))
                .Single(manager => manager != null)).FindProperty("persistentObject");

            Assert.Greater(destroyed.arraySize, 0);
            for (int i = 0; i < destroyed.arraySize; i++)
            {
                Assert.AreNotEqual(panelRoot, destroyed.GetArrayElementAtIndex(i).objectReferenceValue);
            }
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    private static RoomRecord Room(float hpEnd, float damageTaken, int hits)
    {
        return new RoomRecord
        {
            PlayerMaxHealth = 100f,
            PlayerHealth = hpEnd,
            DamageTaken = damageTaken,
            HitsTaken = hits,
            Kills = 4,
            Seconds = 20f
        };
    }
}
