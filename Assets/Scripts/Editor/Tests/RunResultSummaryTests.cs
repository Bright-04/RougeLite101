using NUnit.Framework;
using RougeLite.Run;
using UnityEngine;

public class RunResultSummaryTests
{
    private GameObject playerObject;
    private PlayerStats stats;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("TestPlayer");
        stats = playerObject.AddComponent<PlayerStats>();
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(playerObject);

    [Test]
    public void Loss_ShowsFloorReached()
    {
        Assert.AreEqual("Reached floor 7", RunResultRules.BuildSummaryText(RunResultType.Lose, 0, stats, 7));
    }

    [Test]
    public void Win_ShowsRemainingHp()
    {
        Assert.AreEqual($"HP Remaining: 0/{stats.GetMaxHP()}", RunResultRules.BuildSummaryText(RunResultType.Win, 3, stats, 15));
    }
}
