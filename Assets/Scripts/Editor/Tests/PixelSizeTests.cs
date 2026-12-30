using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>One drawn pixel should be about one art pixel, which is 1/16 unit.</summary>
public class PixelSizeTests
{
    [TestCase("SlimeKing")]
    [TestCase("Bnny")]
    [TestCase("Fireball")]
    [TestCase("Lightning")]
    [TestCase("FrostNova")]
    [TestCase("ArrowStrike")]
    [TestCase("BatFireball")]
    public void Picture_IsNotDrawnFinerThanTheFloor(string name)
    {
        string path = AssetDatabase.FindAssets(name + " t:Prefab", new[] { "Assets/Prefabs" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Single(found => found.EndsWith("/" + name + ".prefab"));

        SpriteRenderer picture = AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<SpriteRenderer>(true)
            .First(part => part.name != "Shadow" && part.sprite != null);
        float pixel = Mathf.Abs(picture.transform.lossyScale.x) / picture.sprite.pixelsPerUnit * 16f;

        Assert.AreEqual(1f, pixel, 0.1f);
        Assert.AreEqual(FilterMode.Point, picture.sprite.texture.filterMode);
    }

    [Test]
    public void NoPicture_IsShrunkByTheImport()
    {
        List<string> shrunk = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Sprites" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path =>
            {
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return false;
                importer.GetSourceTextureWidthAndHeight(out int width, out int height);
                return Mathf.Max(width, height) > importer.maxTextureSize;
            })
            .ToList();

        Assert.IsEmpty(shrunk, string.Join("\n", shrunk));
    }

    [Test]
    public void NoPictureInTheWorld_IsBlurry()
    {
        string[] world = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => !path.Contains("UI"))
            .Concat(new[] { "Assets/Scenes/GameHome.unity", "Assets/Scenes/Dungeon.unity" })
            .ToArray();
        List<string> blurry = AssetDatabase.GetDependencies(world, true)
            .Where(path => path.StartsWith("Assets/Sprites/") && !path.StartsWith("Assets/Sprites/UI/"))
            .Where(path => AssetImporter.GetAtPath(path) is TextureImporter importer && importer.filterMode != FilterMode.Point)
            .ToList();

        Assert.IsEmpty(blurry, string.Join("\n", blurry));
    }

    [Test]
    public void SlimeKing_StaysInPlace_BetweenHisAnimations()
    {
        var king = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Boss/SlimeKing.prefab");
        Sprite idle = BodyPicture.Of(king.transform).Renderer.sprite;

        foreach (AnimationClip clip in king.GetComponent<Animator>().runtimeAnimatorController.animationClips)
        {
            foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(clip))
            {
                foreach (Sprite sprite in AnimationUtility.GetObjectReferenceCurve(clip, binding).Select(key => (Sprite)key.value))
                {
                    Assert.AreEqual(idle.rect.size, sprite.rect.size, sprite.name);
                    Assert.AreEqual(idle.pivot, sprite.pivot, sprite.name);
                    Assert.AreEqual(idle.pixelsPerUnit, sprite.pixelsPerUnit, sprite.name);
                }
            }
        }
    }
}
