using NUnit.Framework;
using System.Reflection;
using UnityEngine;

public class HudValueTests
{
    private GameObject testObject;

    [SetUp]
    public void SetUp() => testObject = new GameObject("TestObject");

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(testObject);

    [Test]
    public void LoadFromData_NotifiesGoldChanged()
    {
        PlayerMoney money = testObject.AddComponent<PlayerMoney>();
        money.SetGold(3200);
        PlayerMoneySaveData data = new PlayerMoneySaveData(money);
        money.SetGold(500);

        int notified = -1;
        money.OnGoldChanged += gold => notified = gold;
        money.LoadFromData(data);

        Assert.AreEqual(3200, money.Gold);
        Assert.AreEqual(3200, notified);
    }

    // Unity does not call Awake on components added in edit mode.
    private SlimeKingHealth CreateBoss()
    {
        SlimeKingHealth boss = testObject.AddComponent<SlimeKingHealth>();
        typeof(SlimeKingHealth)
            .GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance)
            .Invoke(boss, null);
        return boss;
    }

    [Test]
    public void SlimeKing_InvulnerableHit_KeepsHealth()
    {
        SlimeKingHealth boss = CreateBoss();
        float before = boss.CurrentHealth;

        boss.SetInvulnerable(true);
        boss.TakeDamage(10f, testObject.transform);

        Assert.AreEqual(before, boss.CurrentHealth);
    }

    [Test]
    public void SlimeKing_NormalHit_LowersHealth()
    {
        SlimeKingHealth boss = CreateBoss();
        float before = boss.CurrentHealth;

        boss.TakeDamage(10f, testObject.transform);

        Assert.AreEqual(before - 10f, boss.CurrentHealth);
    }
}
