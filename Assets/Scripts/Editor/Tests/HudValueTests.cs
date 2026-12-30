using NUnit.Framework;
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
}
