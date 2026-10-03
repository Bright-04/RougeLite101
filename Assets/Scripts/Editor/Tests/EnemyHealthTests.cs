using System.Linq;
using System.Reflection;
using NUnit.Framework;
using RougeLite.Combat.Damage;
using UnityEditor;
using UnityEngine;

public class EnemyHealthTests
{
    private GameObject enemyObject;

    [SetUp]
    public void SetUp() => enemyObject = new GameObject("TestEnemy");

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(enemyObject);

    [Test]
    public void Hit_LowersHealth()
    {
        EnemyHealth health = Create<EnemyHealth>(20);
        health.TakeDamage(5);
        Assert.AreEqual(15, health.CurrentHealth);
        Assert.IsFalse(health.IsDead);
    }

    [Test]
    public void Death_IsReportedOnce()
    {
        EnemyHealth health = Create<EnemyHealth>(20);
        int deaths = 0;
        enemyObject.GetComponent<EnemyDeathNotifier>().Died += _ => deaths++;

        health.TakeDamage(25);
        health.TakeDamage(25);

        Assert.IsTrue(health.IsDead);
        Assert.AreEqual(1, deaths);
    }

    [Test]
    public void Difficulty_ScalesTheRealHealth_OnlyOnce()
    {
        EnemyHealth health = Create<EnemyHealth>(20);
        DdaRuntimeModifiers modifiers = new DdaRuntimeModifiers(1f, 1.5f, 1f, 1f);

        health.InitializeDda(modifiers);
        health.InitializeDda(modifiers);

        Assert.AreEqual(30, health.MaxHealth);
        Assert.AreEqual(30, health.CurrentHealth);
    }

    [TestCase(2f, 125)]
    [TestCase(0.5f, 80)]
    [TestCase(1.1f, 110)]
    public void Difficulty_ScalesBossesWithinLimits(float multiplier, int expected)
    {
        BossHealth boss = Create<BossHealth>(100);
        boss.InitializeDda(new DdaRuntimeModifiers(1f, multiplier, 1f, 1f));
        Assert.AreEqual(expected, boss.MaxHealth);
    }

    [Test]
    public void InvulnerableBoss_KeepsHealth()
    {
        BossHealth boss = Create<BossHealth>(100);

        boss.SetInvulnerable(true);
        Assert.IsFalse(boss.TakeDamage(10));
        Assert.AreEqual(100, boss.CurrentHealth);

        boss.SetInvulnerable(false);
        Assert.IsTrue(boss.TakeDamage(10));
        Assert.AreEqual(90, boss.CurrentHealth);
    }

    [Test]
    public void OnlyHitsThatHurt_AreReported()
    {
        BossHealth boss = Create<BossHealth>(100);
        int reported = 0;
        void Count(IDamageable target, HitDamage damage) => reported += damage.Amount;
        PlayerDamage.Landed += Count;
        try
        {
            boss.SetInvulnerable(true);
            PlayerDamage.Hit(boss, new HitDamage(5));
            Assert.AreEqual(0, reported);

            boss.SetInvulnerable(false);
            PlayerDamage.Hit(boss, new HitDamage(7));
            Assert.AreEqual(7, reported);
        }
        finally
        {
            PlayerDamage.Landed -= Count;
        }
    }

    [Test]
    public void EveryEnemyPrefab_CanDieProperly()
    {
        EnemyHealth[] enemies = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(path => AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<EnemyHealth>())
            .Where(health => health != null)
            .ToArray();

        Assert.AreEqual(11, enemies.Length);
        foreach (EnemyHealth enemy in enemies)
        {
            Assert.AreEqual(1, enemy.GetComponents<EnemyDeathNotifier>().Length, enemy.name + ": death notifiers");
            Assert.AreEqual(1, enemy.GetComponents<EnemyDeathAnimation>().Length, enemy.name + ": death animations");
            Assert.IsNotNull(enemy.GetComponent<Flash>(), enemy.name + ": flash when hit");
            Assert.IsNotEmpty(enemy.GetComponents<IEnemyBehaviour>(), enemy.name + ": behaviours that stop on death");
        }
    }

    private T Create<T>(int maxHealth) where T : EnemyHealth
    {
        T health = enemyObject.AddComponent<T>();
        TestItems.Set(health, "maxHealth", maxHealth);
        // Unity does not call Awake on components added in edit mode.
        CallAwake(enemyObject.GetComponent<EnemyDeathAnimation>(), typeof(EnemyDeathAnimation));
        CallAwake(health, typeof(EnemyHealth));
        return health;
    }

    private static void CallAwake(Component component, System.Type type)
    {
        type.GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(component, null);
    }
}
