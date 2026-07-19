using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class DirectorTests
{
    private readonly DdaScoreCalculator calculator = new DdaScoreCalculator();
    private GameObject directorObject;
    private AIDirector director;

    [SetUp]
    public void SetUp()
    {
        directorObject = new GameObject("TestDirector");
        director = directorObject.AddComponent<AIDirector>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(directorObject);
    }

    [Test]
    public void PerfectRoom_Scores100()
    {
        Assert.AreEqual(100f, calculator.Calculate(Room(hpEnd: 100f, damageTaken: 0f, hits: 0)), 0.01f);
    }

    [Test]
    public void LosingAnEighthOfHealth_IsNotTheWorstDamageRating()
    {
        float small = calculator.Calculate(Room(hpEnd: 100f, damageTaken: 12.5f, hits: 0));
        float large = calculator.Calculate(Room(hpEnd: 100f, damageTaken: 60f, hits: 0));

        Assert.AreEqual(95f, small, 0.01f);
        Assert.AreEqual(76f, large, 0.01f);
    }

    [Test]
    public void TwoHits_AreNotTheWorstHitRating()
    {
        float two = calculator.Calculate(Room(hpEnd: 100f, damageTaken: 0f, hits: 2));
        float six = calculator.Calculate(Room(hpEnd: 100f, damageTaken: 0f, hits: 6));

        Assert.AreEqual(93.33f, two, 0.01f);
        Assert.AreEqual(80f, six, 0.01f);
    }

    [TestCase(100f, 0f, 0, DdaProfileType.Challenge)]
    [TestCase(65f, 35f, 4, DdaProfileType.Balanced)]
    [TestCase(20f, 30f, 3, DdaProfileType.Assist)]
    [TestCase(45f, 55f, 5, DdaProfileType.Assist)]
    public void RoomResult_ChoosesTheDifficulty(float hpEnd, float damageTaken, int hits, DdaProfileType expected)
    {
        director.OnRoomCleared(Room(hpEnd, damageTaken, hits));
        Assert.AreEqual(expected, director.CurrentProfileType);
    }

    [Test]
    public void FirstRoomResult_SurvivesTheDirectorsFirstFrame()
    {
        director.OnRoomCleared(Room(hpEnd: 10f, damageTaken: 90f, hits: 8));

        typeof(AIDirector).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(director, null);

        Assert.AreEqual(DdaProfileType.Assist, director.CurrentProfileType);
    }

    private DdaTelemetryService.RoomTelemetrySample Room(float hpEnd, float damageTaken, int hits)
    {
        DdaTelemetryService.RoomTelemetrySample sample = new DdaTelemetryService.RoomTelemetrySample
        {
            playerMaxHp = 100f,
            playerHpEnd = hpEnd,
            damageTaken = damageTaken,
            hitsTaken = hits,
            enemiesKilled = 4,
            clearTime = 20f
        };
        sample.score = calculator.Calculate(sample);
        return sample;
    }
}
