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

    [Test]
    public void EveryEnemyProjectilePrefab_IsComplete()
    {
        GameObject[] prefabs = AssetDatabase
            .FindAssets("t:Prefab", new[] { "Assets/Prefabs/Projectiles", "Assets/Prefabs/Hitbox" })
            .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(prefab => prefab.GetComponent<EnemyHitbox>() != null)
            .ToArray();

        Assert.AreEqual(8, prefabs.Length);
        foreach (GameObject prefab in prefabs)
        {
            Assert.AreEqual(0, GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(prefab), prefab.name);
            Assert.IsTrue(prefab.GetComponentsInChildren<Collider2D>().All(body => body.isTrigger), prefab.name);
            float damage = new SerializedObject(prefab.GetComponent<EnemyHitbox>()).FindProperty("damage").floatValue;
            Assert.That(damage, Is.InRange(5f, 30f), prefab.name);
        }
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
