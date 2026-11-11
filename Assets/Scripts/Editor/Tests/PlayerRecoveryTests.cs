using System.Reflection;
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
        stats = TestPlayer.AddTo(playerObject);
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(playerObject);

    [Test]
    public void RestoreForHub_AfterDeath_PlayerIsAliveAndTakesDamage()
    {
        SetDead();

        stats.RestoreForHub();

        Assert.IsFalse(stats.IsDead);
        Assert.AreEqual(100f, stats.CurrentHealth);
        Assert.IsTrue(stats.TakeDamage(10f));
        Assert.AreEqual(90f, stats.CurrentHealth);
    }

    [Test]
    public void ReturningToTheHub_HealsAndPlacesThePlayer()
    {
        SetDead();
        playerObject.transform.position = new Vector3(40f, -25f);

        HubReturn.Prepare(stats);

        Assert.IsFalse(stats.IsDead);
        Assert.AreEqual(HubReturn.SpawnPosition, (Vector2)playerObject.transform.position);
    }

    [Test]
    public void RestoreForHub_ClearsBlessings()
    {
        stats.AddBonus(StatType.AttackDamage, 20f);
        stats.RestoreForHub();
        Assert.AreEqual(4f, stats.Get(StatType.AttackDamage));
    }

    [Test]
    public void SecondHit_RightAfterTheFirst_DoesNothing()
    {
        Assert.IsTrue(stats.TakeDamage(10f));
        Assert.IsFalse(stats.TakeDamage(10f));
        Assert.AreEqual(90f, stats.CurrentHealth);
    }

    [Test]
    public void Dash_DoesNotShortenProtectionAfterAHit()
    {
        stats.TriggerInvincibility(5f);
        stats.TriggerInvincibility(0.2f);
        Assert.AreEqual(5f, (float)typeof(PlayerStats).GetField("damageTimer", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(stats));
    }

    [TestCase(0f, 90f)]
    [TestCase(25f, 95f)]
    [TestCase(75f, 97.5f)]
    [TestCase(-25f, 85f)]
    public void Defense_TakesAShareOfEveryHit(float defense, float healthLeft)
    {
        stats.AddBonus(StatType.Defense, defense);
        stats.TakeDamage(10f);
        Assert.AreEqual(healthLeft, stats.CurrentHealth, 0.001f);
    }

    [Test]
    public void EveryHitHurts()
    {
        stats.AddBonus(StatType.Defense, 1000f);
        stats.TakeDamage(10f);
        Assert.AreEqual(99f, stats.CurrentHealth);
    }

    [Test]
    public void LosingMaxHealth_NeverLeavesMoreThanTheMaximum()
    {
        stats.AddBonus(StatType.MaxHealth, -50f);
        Assert.AreEqual(50f, stats.CurrentHealth);
        stats.AddBonus(StatType.MaxHealth, 50f);
        Assert.AreEqual(100f, stats.CurrentHealth);
    }

    [Test]
    public void SavedPlayer_KeepsLevel_AndStartsHealthy()
    {
        stats.GainExperience(30f);
        SetDead();
        string json = JsonUtility.ToJson(new PlayerStatsData(stats));

        stats.LoadFromData(JsonUtility.FromJson<PlayerStatsData>(json));

        Assert.IsFalse(stats.IsDead);
        Assert.AreEqual(2, stats.Sheet.Level);
        Assert.AreEqual(5f, stats.Sheet.Experience);
        Assert.AreEqual(120f, stats.CurrentHealth);
    }

    [Test]
    public void SaveFromBeforeTheStatSheet_StillLoads()
    {
        const string json = "{\"level\":2.0,\"currentExp\":5.0,\"levelUpExp\":22.0,\"maxHP\":120.0,\"maxStamina\":60.0}";
        stats.LoadFromData(JsonUtility.FromJson<PlayerStatsData>(json));
        Assert.AreEqual(2, stats.Sheet.Level);
        Assert.AreEqual(8f, stats.Get(StatType.AttackDamage));
    }

    [Test]
    public void WarBlessing_GivesItsWrittenBonuses()
    {
        BuffSO war = AssetDatabase.LoadAssetAtPath<BuffSO>("Assets/ScriptableObjects/Buff/War.asset");
        PlayerStatModifierSO.ApplyAll(war.modifiersData, playerObject);

        Assert.AreEqual(0.2f, stats.Get(StatType.CritChance), 0.0001f);
        Assert.AreEqual(1.75f, stats.Get(StatType.CritDamage), 0.0001f);
        Assert.AreEqual(85f, stats.MaxHealth);
        Assert.AreEqual(10f, stats.Get(StatType.AttackDamage));
    }

    [Test]
    public void Blessings_CanBeTakenOnEveryFloor([Values("War", "Lust")] string blessing)
    {
        BuffSO buff = AssetDatabase.LoadAssetAtPath<BuffSO>($"Assets/ScriptableObjects/Buff/{blessing}.asset");
        for (int floor = 0; floor < 4; floor++)
        {
            PlayerStatModifierSO.ApplyAll(buff.modifiersData, playerObject);
        }

        Assert.GreaterOrEqual(stats.MaxHealth, 40f);
        Assert.Less(stats.Sheet.DamageAfterDefense(10f), 15f);
        Assert.Greater(stats.Sheet.DamageAfterDefense(10f), 5f);
    }

    [Test]
    public void EveryStatue_GivesItsOwnBlessing([Values("War", "Lust")] string blessing)
    {
        GameObject statue = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Construction/Pantheons/{blessing}.prefab");
        StringAssert.Contains($"Blessing of {blessing}", statue.GetComponentInChildren<BuffStatue>().GetInteractionText(null));
    }

    [Test]
    public void PlayerPrefab_HasItsStats()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Scenes Management/Player.prefab");
        StatSheet sheet = prefab.GetComponent<PlayerStats>().Sheet;
        Assert.AreEqual(100f, sheet.Get(StatType.MaxHealth));
        Assert.AreEqual(4f, sheet.Get(StatType.AttackDamage));
        Assert.AreEqual(10f, sheet.Get(StatType.MoveSpeed));
        Assert.AreEqual(10f, sheet.ExperienceToNextLevel);
    }

    private void SetDead()
    {
        TestItems.SetPrivate(stats, nameof(PlayerStats.IsDead), true);
        TestItems.SetPrivate(stats, nameof(PlayerStats.CurrentHealth), 0f);
    }
}
