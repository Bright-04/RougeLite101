using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

public class SlimeTests
{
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

    [TestCase("Enemies/Slime_Forest")]
    [TestCase("Enemies/Slime_Ice")]
    [TestCase("Enemies/Slime_Magma")]
    public void HitArea_ReachesAPlayerInAttackRange(string prefabName)
    {
        GameObject slime = Object.Instantiate(LoadPrefab(prefabName));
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

    [TestCase("Slime_Forest")]
    [TestCase("Slime_Ice")]
    [TestCase("Slime_Magma")]
    public void EveryAnimation_UsesItsOwnFrames(string prefabName)
    {
        foreach (AnimationClip clip in LoadAnimator(prefabName).animationClips)
        {
            string action = clip.name.Split('_')[^2];
            foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
            {
                string layer = binding.path switch { "BodyRenderer" => "_body", "ShadowRenderer" => "_shadow", _ => "" };
                string[] frames = AnimationUtility.GetObjectReferenceCurve(clip, binding).Select(key => key.value.name).ToArray();
                int first = int.Parse(frames[0].Split('_')[^1]);

                for (int i = 0; i < frames.Length; i++)
                {
                    StringAssert.EndsWith($"_{action}{layer}_{first + i}", frames[i], clip.name);
                }

                int row = Array.IndexOf(new[] { "Down", "Up", "Left", "Right" }, clip.name.Split('_')[^1]);
                Assert.AreEqual(row * frames.Length, first, $"{clip.name} {binding.path} shows the wrong direction.");
            }
        }
    }

    [TestCase("Slime_Forest")]
    [TestCase("Slime_Ice")]
    [TestCase("Slime_Magma")]
    public void EveryAttackAndHurtAnimation_Ends_WhereverTheSlimeLooks(string prefabName)
    {
        RuntimeAnimatorController animator = LoadAnimator(prefabName);
        AnimatorController controller = (AnimatorController)(animator is AnimatorOverrideController variant ? variant.runtimeAnimatorController : animator);
        foreach (string stateName in new[] { "Attack", "Hurt" })
        {
            AnimatorState state = controller.layers[0].stateMachine.states.Single(child => child.state.name == stateName).state;
            Assert.IsTrue(state.transitions.Any(transition => transition.hasExitTime && transition.conditions.Length == 0), stateName);
        }
    }

    [TestCase("Slime_Forest")]
    [TestCase("Slime_Ice")]
    [TestCase("Slime_Magma")]
    public void DeathAnimation_IsNotCutOff(string prefabName)
    {
        SerializedObject death = new SerializedObject(LoadPrefab($"Enemies/{prefabName}").GetComponent<EnemyDeathAnimation>());
        float seconds = death.FindProperty("deathDelay").floatValue + death.FindProperty("fadeOutDuration").floatValue;

        foreach (AnimationClip clip in LoadAnimator(prefabName).animationClips.Where(clip => clip.name.Contains("_Death_")))
        {
            Assert.GreaterOrEqual(seconds, clip.length - 0.01f, clip.name);
        }
    }

    private static RuntimeAnimatorController LoadAnimator(string prefabName)
    {
        return LoadPrefab($"Enemies/{prefabName}").GetComponent<Animator>().runtimeAnimatorController;
    }

    private static GameObject LoadPrefab(string path)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{path}.prefab");
    }

    private static SlimeBehaviorProfile LoadProfile(string prefabName)
    {
        SerializedProperty property = new SerializedObject(LoadPrefab(prefabName).GetComponent<SlimeAI>()).FindProperty("behaviorProfile");

        // A copy, so that the test cannot change the prefab.
        return JsonUtility.FromJson<SlimeBehaviorProfile>(JsonUtility.ToJson(property.boxedValue));
    }
}
