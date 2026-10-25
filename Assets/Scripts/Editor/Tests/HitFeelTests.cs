using NUnit.Framework;
using UnityEngine;

/// <summary>Springs, hit weight and recoil: the numbers behind how a hit feels.</summary>
public class HitFeelTests
{
    private const float Frame = 1f / 60f;

    [TestCase(0.3f)]
    [TestCase(0.6f)]
    [TestCase(0.9f)]
    public void Spring_PunchReachesItsSize_ThenComesToRest(float damping)
    {
        var spring = new Spring(4f, damping);
        spring.Punch(0.5f);

        float highest = 0f;
        for (int i = 0; i < 2000; i++)
        {
            spring.Step(0.001f);
            highest = Mathf.Max(highest, spring.Value);
        }

        Assert.AreEqual(0.5f, highest, 0.005f);
        Assert.AreEqual(0f, spring.Value, 0.01f);
    }

    [Test]
    public void Spring_IsTheSameAtEveryFrameRate()
    {
        var slow = new Spring(5f, 0.4f);
        var fast = new Spring(5f, 0.4f);
        slow.Punch(1f);
        fast.Punch(1f);

        for (int i = 0; i < 6; i++) slow.Step(Frame * 4f);
        for (int i = 0; i < 24; i++) fast.Step(Frame);

        Assert.AreEqual(fast.Value, slow.Value, 0.0001f);
    }

    [Test]
    public void Spring_StaysCalm_AfterAVeryLongFrame()
    {
        var spring = new Spring(5f, 0.4f);
        spring.Punch(1f);
        spring.Step(10f);

        Assert.AreEqual(0f, spring.Value, 0.0001f);
    }

    [Test]
    public void EnemyHit_GetsHeavier_FromSmallHitToBossKill()
    {
        HitImpact[] impacts =
        {
            HitImpact.OnEnemy(0.05f, false, false, false),
            HitImpact.OnEnemy(0.6f, false, false, false),
            HitImpact.OnEnemy(0.6f, true, false, false),
            HitImpact.OnEnemy(0.6f, false, true, false),
            HitImpact.OnEnemy(0.6f, false, true, true)
        };

        for (int i = 1; i < impacts.Length; i++)
        {
            Assert.Greater(impacts[i].Freeze, impacts[i - 1].Freeze, "freeze " + i);
            Assert.Greater(impacts[i].Shake, impacts[i - 1].Shake, "shake " + i);
            Assert.Greater(impacts[i].Kick, impacts[i - 1].Kick, "kick " + i);
            Assert.Greater(impacts[i].Squash, impacts[i - 1].Squash, "squash " + i);
        }
    }

    [Test]
    public void PlayerHit_GrowsWithTheDamage_ButHasALimit()
    {
        HitImpact small = HitImpact.OnPlayer(0.02f);
        HitImpact large = HitImpact.OnPlayer(0.4f);
        HitImpact deadly = HitImpact.OnPlayer(5f);

        Assert.Greater(large.Shake, small.Shake);
        Assert.Greater(large.Freeze, small.Freeze);
        Assert.LessOrEqual(deadly.Freeze, 0.12f);
        Assert.LessOrEqual(deadly.Shake, 0.3f);
    }

    [Test]
    public void Recoil_IsStrongerForSlowWeapons_ButHasALimit()
    {
        Assert.Greater(ProjectileWeapon.RecoilOf(1f), ProjectileWeapon.RecoilOf(0.35f));
        Assert.AreEqual(ProjectileWeapon.RecoilOf(3f), ProjectileWeapon.RecoilOf(10f));
    }
}
