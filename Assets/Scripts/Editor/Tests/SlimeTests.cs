using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class SlimeTests
{
    [TestCase("Slime", 6f, 9f, 1f, 6f, 1.1f)]
    [TestCase("Enemies/Slime_Forest", 6f, 9f, 1f, 6f, 1.1f)]
    [TestCase("Enemies/Slime_Ice", 5.5f, 8.5f, 0.9f, 5f, 1.35f)]
    [TestCase("Enemies/Slime_Magma", 6.5f, 10f, 1.12f, 8f, 0.95f)]
    public void Prefab_KeepsItsTuning(string prefabName, float detection, float loseInterest, float chaseSpeed, float damage, float cooldown)
    {
        SlimeBehaviorProfile profile = LoadProfile(prefabName);

        Assert.AreEqual(detection, profile.detectionRange, 0.001f);
        Assert.AreEqual(loseInterest, profile.loseInterestRange, 0.001f);
        Assert.AreEqual(chaseSpeed, profile.chaseSpeedMultiplier, 0.001f);
        Assert.AreEqual(damage, profile.attackDamage, 0.001f);
        Assert.AreEqual(cooldown, profile.attackCooldown, 0.001f);
    }

    [TestCase("Slime")]
    [TestCase("Enemies/Slime_Forest")]
    [TestCase("Enemies/Slime_Ice")]
    [TestCase("Enemies/Slime_Magma")]
    public void Prefab_HasNoContradictingValues(string prefabName)
    {
        SlimeBehaviorProfile profile = LoadProfile(prefabName);
        string before = JsonUtility.ToJson(profile);

        profile.Validate();

        Assert.AreEqual(before, JsonUtility.ToJson(profile));
    }

    [TestCase("Slime")]
    [TestCase("Enemies/Slime_Forest")]
    [TestCase("Enemies/Slime_Ice")]
    [TestCase("Enemies/Slime_Magma")]
    public void HitArea_ReachesAPlayerInAttackRange(string prefabName)
    {
        GameObject slime = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{prefabName}.prefab"));
        try
        {
            Physics2D.SyncTransforms();
            SlimeBehaviorProfile profile = LoadProfile(prefabName);
            Vector2 size = slime.GetComponent<Collider2D>().bounds.size;
            float neededReach = Mathf.Max(size.x, size.y) * 0.5f + profile.attackRange;

            Assert.Greater(profile.attackHitOffset.y + profile.attackHitRadius, neededReach);
        }
        finally
        {
            Object.DestroyImmediate(slime);
        }
    }

    private static SlimeBehaviorProfile LoadProfile(string prefabName)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{prefabName}.prefab");
        SerializedProperty property = new SerializedObject(prefab.GetComponent<SlimeAI>()).FindProperty("behaviorProfile");

        // A copy, so that the test cannot change the prefab.
        return JsonUtility.FromJson<SlimeBehaviorProfile>(JsonUtility.ToJson(property.boxedValue));
    }
}
