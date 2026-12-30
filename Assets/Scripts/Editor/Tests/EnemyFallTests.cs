using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class EnemyFallTests
{
    private static IEnumerable<string> Enemies()
    {
        return AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<EnemyHealth>());
    }

    [TestCaseSource(nameof(Enemies))]
    public void EveryEnemy_HasADrawnDeath(string path)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var death = prefab.GetComponent<EnemyDeathAnimation>();
        if (!death.HasFall)
        {
            var animator = prefab.GetComponent<Animator>().runtimeAnimatorController;
            Assert.IsTrue(animator.animationClips.Any(clip => clip.name.Contains("Death")), "neither frames nor an animation");
            return;
        }

        Sprite alive = BodyPicture.Of(prefab.transform).Renderer.sprite;
        SerializedProperty frames = new SerializedObject(death).FindProperty("fallFrames");
        for (int i = 0; i < frames.arraySize; i++)
        {
            var frame = (Sprite)frames.GetArrayElementAtIndex(i).objectReferenceValue;
            Assert.IsNotNull(frame);
            Assert.AreEqual(alive.pixelsPerUnit, frame.pixelsPerUnit, frame.name);
            Assert.AreEqual(alive.rect.size, frame.rect.size, frame.name);
            Assert.AreEqual(alive.pivot, frame.pivot, frame.name);
        }
    }

    [Test]
    public void Bat_FallsDownToItsShadow()
    {
        var bat = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bat.prefab");
        float height = new SerializedObject(bat.GetComponent<EnemyDeathAnimation>()).FindProperty("fallHeight").floatValue;
        float shadow = bat.transform.Find("Shadow").GetComponent<SpriteRenderer>().bounds.center.y;
        float body = BodyPicture.Of(bat.transform).transform.position.y;

        Assert.AreEqual(body - shadow, height, 0.3f);
    }

    [Test]
    public void Bat_KilledWhileAiming_LosesTheWarningColor()
    {
        var bat = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Bat.prefab"));
        try
        {
            SpriteRenderer picture = BodyPicture.Of(bat.transform).Renderer;
            Color normal = picture.color;
            Call(bat.GetComponent<EnemyMover>(), "Awake");
            Call(bat.GetComponent<BatAI>(), "Awake");

            picture.color = Color.red;
            Call(bat.GetComponent<BatAI>(), "OnDisable");

            Assert.AreEqual(normal, picture.color);
        }
        finally
        {
            Object.DestroyImmediate(bat);
        }
    }

    private static void Call(MonoBehaviour script, string method)
    {
        script.GetType().GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(script, null);
    }

    [Test]
    public void DroppedBody_LiesLower_InUnits()
    {
        var character = new GameObject("Bat");
        try
        {
            character.transform.localScale = Vector3.one * 2f;
            var picture = new GameObject("Picture", typeof(SpriteRenderer)).AddComponent<BodyPicture>();
            picture.transform.SetParent(character.transform, false);

            picture.Drop = 3f;
            picture.SetShape(0f);

            Assert.AreEqual(-3f, picture.transform.position.y, 0.001f);
        }
        finally
        {
            Object.DestroyImmediate(character);
        }
    }
}
