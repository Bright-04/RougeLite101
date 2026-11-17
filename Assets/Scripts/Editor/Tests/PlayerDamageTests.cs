using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class PlayerDamageTests
{
    private StatSheet sheet;

    [SetUp]
    public void SetUp() => sheet = TestPlayer.CreateSheet();

    // 10 weapon damage + 4 attack damage, 10% crit chance, 1.5x crit damage.
    [TestCase(0.5f, 14)]
    [TestCase(0.1f, 14)]
    [TestCase(0.05f, 21)]
    public void Weapon_AddsAttackDamage_ThenCrits(float roll, int expected)
    {
        Assert.AreEqual(expected, PlayerDamage.Weapon(10f, 1f, sheet, roll).Amount);
    }

    [Test]
    public void AttackDamage_IsWorthTheSame_WithEveryWeapon()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:WeaponDefinitionSO"))
        {
            WeaponDefinitionSO weapon = AssetDatabase.LoadAssetAtPath<WeaponDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid));
            int hits = weapon.IsMeleeAttack ? 1 : weapon.ProjectileCount;
            Assert.AreEqual(2f, weapon.AttackDamageShare * hits / weapon.Cooldown, 0.001f, weapon.name);
        }
    }

    [Test]
    public void SlowWeapon_AddsMoreAttackDamage()
    {
        Assert.AreEqual(18, PlayerDamage.Weapon(10f, 2f, sheet, 0.5f).Amount);
    }

    [TestCase(0.5f, false)]
    [TestCase(0.05f, true)]
    public void Weapon_TellsIfTheHitIsCritical(float roll, bool expected)
    {
        Assert.AreEqual(expected, PlayerDamage.Weapon(10f, 1f, sheet, roll).IsCritical);
    }

    [Test]
    public void NoCritChance_MeansNoCrit()
    {
        sheet.AddBonus(StatType.CritChance, -1f);
        Assert.AreEqual(14, PlayerDamage.Weapon(10f, 1f, sheet, 0f).Amount);
    }

    [Test]
    public void Spell_AddsAbilityPower_AndIgnoresAttackDamageAndCrit()
    {
        sheet.AddBonus(StatType.CritChance, 1f);
        sheet.AddBonus(StatType.AttackDamage, 50f);
        Assert.AreEqual(25, PlayerDamage.Spell(20f, sheet).Amount);
    }

    [TestCase("Assets/Prefabs/Arrow.prefab", true)]
    [TestCase("Assets/Prefabs/Arrow.prefab", false)]
    [TestCase("Assets/Prefabs/Fireball.prefab", true)]
    public void Projectile_HitsAnEnemyOnce_EvenIfItsBodyIsATrigger(string prefabPath, bool isTrigger)
    {
        GameObject enemy = new GameObject("TestEnemy", typeof(BoxCollider2D), typeof(EnemyHealth));
        GameObject shot = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
        try
        {
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            TestItems.SetPrivate(health, "<CurrentHealth>k__BackingField", 100);
            BoxCollider2D body = enemy.GetComponent<BoxCollider2D>();
            body.isTrigger = isTrigger;

            // The pool component keeps the shot alive, so a second touch can be tried.
            shot.AddComponent<PooledProjectile>();
            PlayerProjectile projectile = shot.GetComponent<PlayerProjectile>();
            projectile.Launch(Vector2.up, new HitDamage(14));
            Touch(projectile, body);
            Touch(projectile, body);

            Assert.AreEqual(86, health.CurrentHealth);
        }
        finally
        {
            Object.DestroyImmediate(shot);
            Object.DestroyImmediate(enemy);
        }
    }

    private static void Touch(PlayerProjectile projectile, Collider2D other)
    {
        typeof(PlayerProjectile).GetMethod("OnTriggerEnter2D", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(projectile, new object[] { other });
    }
}
