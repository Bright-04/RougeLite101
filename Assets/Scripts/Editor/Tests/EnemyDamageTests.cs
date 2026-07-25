using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class EnemyDamageTests
{
    private GameObject playerObject;
    private GameObject enemyObject;
    private PlayerStats player;

    [SetUp]
    public void SetUp()
    {
        playerObject = new GameObject("TestPlayer", typeof(BoxCollider2D));
        player = TestPlayer.AddTo(playerObject);
        enemyObject = new GameObject("TestEnemy");
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(playerObject);
        Object.DestroyImmediate(enemyObject);
    }

    [Test]
    public void SmallHit_StaysSmall()
    {
        Assert.IsTrue(EnemyDamage.Hit(playerObject, 5f, false, enemyObject.transform, 0f));
        Assert.AreEqual(95f, player.CurrentHealth);
    }

    [Test]
    public void HitDuringProtection_DoesNotPushThePlayer()
    {
        Knockback knockback = playerObject.AddComponent<Knockback>();
        player.TriggerInvincibility(1f);

        Assert.IsTrue(EnemyDamage.Hit(playerObject, 5f, false, enemyObject.transform, 10f));

        Assert.AreEqual(100f, player.CurrentHealth);
        Assert.IsFalse(knockback.gettingKnockedBack);
    }

    [Test]
    public void OtherObjects_AreNotHit()
    {
        Assert.IsFalse(EnemyDamage.Hit(enemyObject, 5f, false, enemyObject.transform, 0f));
    }

    [TestCase(0.5f, false, 5f)]
    [TestCase(1.5f, false, 15f)]
    [TestCase(0.5f, true, 8f)]
    [TestCase(1.5f, true, 12.5f)]
    public void Difficulty_ScalesBossDamageLess(float multiplier, bool isBoss, float expected)
    {
        DdaRuntimeModifiers modifiers = new DdaRuntimeModifiers(1f, 1f, multiplier, 1f);
        Assert.AreEqual(expected, modifiers.ScaleDamage(10f, isBoss), 0.0001f);
    }

    [Test]
    public void Hitbox_HurtsOnlyOnce()
    {
        EnemyHitbox hitbox = enemyObject.AddComponent<EnemyHitbox>();
        SerializedObject serialized = new SerializedObject(hitbox);
        serialized.FindProperty("destroyOnHit").boolValue = false;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        Touch(hitbox);
        TestItems.SetPrivate(player, "damageTimer", 0f);
        Touch(hitbox);

        Assert.AreEqual(90f, player.CurrentHealth);
    }

    [Test]
    public void DisabledContactDamage_DoesNotHurt()
    {
        EnemyDamageSource contact = enemyObject.AddComponent<EnemyDamageSource>();
        contact.enabled = false;
        Touch(contact);
        Assert.AreEqual(100f, player.CurrentHealth);
    }

    [TestCase("Projectiles/ArrowStrike", 10f, 0f, 0f)]
    [TestCase("Projectiles/BatFireball", 8f, 8f, 4f)]
    [TestCase("Projectiles/BigSlash", 10f, 10f, 3f)]
    [TestCase("Projectiles/EnergBall", 10f, 0f, 5f)]
    [TestCase("Projectiles/FireStorm", 20f, 0f, 4f)]
    [TestCase("Projectiles/SlimeBlob", 10f, 10f, 6f)]
    [TestCase("Projectiles/TribalArrow", 10f, 0f, 5f)]
    [TestCase("Hitbox/BnnySlashHitbox", 10f, 10f, 0.25f)]
    public void HitboxPrefab_HasItsValues(string path, float damage, float knockback, float lifetime)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{path}.prefab");
        SerializedObject hitbox = new SerializedObject(prefab.GetComponent<EnemyHitbox>());

        Assert.AreEqual(0, GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(prefab));
        Assert.IsTrue(prefab.GetComponentsInChildren<Collider2D>().All(body => body.isTrigger));
        Assert.AreEqual(damage, hitbox.FindProperty("damage").floatValue);
        Assert.AreEqual(knockback, hitbox.FindProperty("knockbackForce").floatValue);
        Assert.AreEqual(lifetime, hitbox.FindProperty("lifetime").floatValue);
    }

    [TestCase("BatFireball", 6f)]
    [TestCase("BigSlash", 12f)]
    [TestCase("EnergBall", 4f)]
    [TestCase("FireStorm", 8f)]
    [TestCase("SlimeBlob", 6f)]
    [TestCase("TribalArrow", 6f)]
    public void ProjectilePrefab_HasItsSpeed(string prefabName, float speed)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Projectiles/{prefabName}.prefab");
        Assert.AreEqual(speed, new SerializedObject(prefab.GetComponent<EnemyProjectile>()).FindProperty("speed").floatValue);
    }

    [TestCase("Skeleton Archer")]
    [TestCase("SkeletonMage")]
    [TestCase("TribalArcher")]
    [TestCase("TribalMage")]
    public void RangedEnemyPrefab_IsComplete(string prefabName)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Enemies/{prefabName}.prefab");

        Assert.AreEqual(0, prefab.GetComponentsInChildren<Transform>(true)
            .Sum(child => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject)));
        Assert.AreEqual(1, prefab.GetComponents<RangedEnemyAI>().Length);

        SerializedProperty property = new SerializedObject(prefab.GetComponents<EnemyAttack>().Single()).GetIterator();
        while (property.NextVisible(true))
        {
            if (property.propertyType == SerializedPropertyType.ObjectReference)
            {
                Assert.IsNotNull(property.objectReferenceValue, property.name);
            }
        }
    }

    private void Touch(Component attack)
    {
        attack.GetType().GetMethod("OnTriggerEnter2D", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(attack, new object[] { playerObject.GetComponent<Collider2D>() });
    }
}
