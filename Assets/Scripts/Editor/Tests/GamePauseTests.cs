using NUnit.Framework;
using UnityEngine;

public class GamePauseTests
{
    private readonly object first = new object();
    private readonly object second = new object();

    [SetUp]
    public void SetUp() => GamePause.Clear();

    [TearDown]
    public void TearDown() => GamePause.Clear();

    [Test]
    public void Request_StopsTime_ReleaseResumes()
    {
        Assert.AreEqual(1f, Time.timeScale);

        GamePause.Request(first);
        Assert.IsTrue(GamePause.IsPaused);
        Assert.AreEqual(0f, Time.timeScale);

        GamePause.Release(first);
        Assert.IsFalse(GamePause.IsPaused);
        Assert.AreEqual(1f, Time.timeScale);
    }

    [Test]
    public void TwoOwners_TimeResumesOnlyAfterBothRelease()
    {
        GamePause.Request(first);
        GamePause.Request(second);

        GamePause.Release(first);
        Assert.AreEqual(0f, Time.timeScale);

        GamePause.Release(second);
        Assert.AreEqual(1f, Time.timeScale);
    }

    [Test]
    public void ReleaseByStranger_DoesNotResume()
    {
        GamePause.Request(first);
        GamePause.Release(second);
        Assert.AreEqual(0f, Time.timeScale);
    }

    [Test]
    public void EndOfAHitFreeze_DoesNotEndAPause()
    {
        GamePause.IsFrozen = true;
        Assert.AreEqual(0f, Time.timeScale);

        GamePause.Request(first);
        GamePause.IsFrozen = false;
        Assert.AreEqual(0f, Time.timeScale);

        GamePause.Release(first);
        Assert.AreEqual(1f, Time.timeScale);
    }

    [Test]
    public void Clear_ResumesTime()
    {
        GamePause.Request(first);
        GamePause.Request(second);
        GamePause.Clear();
        Assert.IsFalse(GamePause.IsPaused);
        Assert.AreEqual(1f, Time.timeScale);
    }
}
