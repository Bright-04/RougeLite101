using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class BodyPictureTests
{
    private static IEnumerable<string> Characters()
    {
        return AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path =>
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                return prefab.GetComponent<EnemyHealth>() || prefab.GetComponent<PlayerStats>() || prefab.GetComponent<ScarecrowTestDummy>();
            });
    }

    [TestCaseSource(nameof(Characters))]
    public void Picture_IsAwayFromTheColliders(string path)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        BodyPicture picture = BodyPicture.Of(prefab.transform);

        Assert.IsNotNull(picture, "no BodyPicture");
        Assert.AreNotSame(prefab, picture.gameObject);
        Assert.IsNull(prefab.GetComponent<SpriteRenderer>(), "a second picture on the character itself");
        Assert.IsNull(picture.GetComponentInChildren<Collider2D>(true));
        Assert.IsNotNull(picture.Renderer.sprite);
    }

    [TestCaseSource(nameof(Characters))]
    public void EveryAnimation_FindsItsPicture(string path)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var animator = prefab.GetComponent<Animator>();
        if (animator == null)
        {
            return;
        }

        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
            {
                Assert.IsNotNull(AnimationUtility.GetAnimatedObject(prefab, binding), $"{clip.name} moves '{binding.path}'");
            }
        }
    }

    [TestCase(0.3f)]
    [TestCase(-0.3f)]
    public void Shape_KeepsTheFeetOnTheFloor(float flatness)
    {
        var character = new GameObject("Character");
        try
        {
            var picture = new GameObject("Picture", typeof(SpriteRenderer)).AddComponent<BodyPicture>();
            picture.transform.SetParent(character.transform, false);
            picture.transform.localPosition = new Vector3(0f, -0.3f, 0f);
            var data = new SerializedObject(picture);
            data.FindProperty("feetHeight").floatValue = -0.5f;
            data.ApplyModifiedPropertiesWithoutUndo();

            picture.SetShape(flatness);

            Assert.AreEqual(-0.8f, picture.transform.TransformPoint(0f, -0.5f, 0f).y, 0.0001f);
            Assert.AreEqual(1f + flatness, picture.transform.localScale.x, 0.0001f);

            picture.SetShape(0f);
            Assert.AreEqual(-0.3f, picture.transform.localPosition.y, 0.0001f, "back where it was");
        }
        finally
        {
            Object.DestroyImmediate(character);
        }
    }
}
