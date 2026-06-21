using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class PlayerRecoveryTests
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
    public void TearDown()
    {
        Object.DestroyImmediate(playerObject);
    }

    [Test]
    public void RestoreForHub_AfterDeath_PlayerIsAliveAndTakesDamage()
    {
        SetDead();

        stats.RestoreForHub();

        Assert.IsFalse(stats.IsDead);
        Assert.AreEqual(stats.GetMaxHP(), stats.GetCurrentHP());

        stats.TakeDamage(10f);
        Assert.Less(stats.GetCurrentHP(), stats.GetMaxHP());
    }

    [Test]
    public void RestoreForHub_ClearsTemporaryBuffs()
    {
        float baseDamage = stats.GetAttackDamage();
        stats.BuffAttackDamage(20f);

        stats.RestoreForHub();

        Assert.AreEqual(baseDamage, stats.GetAttackDamage());
    }

    [Test]
    public void LoadFromData_WithZeroHp_RestoresFullHp()
    {
        SetDead();
        PlayerStatsData data = new PlayerStatsData(stats);
        Assert.AreEqual(0f, data.currentHP);

        stats.LoadFromData(data);

        Assert.AreEqual(stats.GetMaxHP(), stats.GetCurrentHP());
    }

    private void SetDead()
    {
        SerializedObject serialized = new SerializedObject(stats);
        serialized.FindProperty("isDead").boolValue = true;
        serialized.FindProperty("currentHP").floatValue = 0f;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
