using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>The boss bar must not cover the boss.</summary>
public class BossViewTests
{
    private const float HalfView = 10f;

    [TestCase(-3f)]
    [TestCase(0f)]
    [TestCase(7f)]
    public void Camera_StaysOnThePlayer_WhileTheHeadIsFree(float head)
    {
        Assert.AreEqual(0f, CameraFollow.LeanFor(head, HalfView));
    }

    [Test]
    public void Camera_GoesUp_ButNeverLosesThePlayer()
    {
        Assert.Greater(CameraFollow.LeanFor(9f, HalfView), 1f);
        Assert.Less(CameraFollow.LeanFor(100f, HalfView), HalfView * 0.6f);
    }

    // In his jump the king leaves the screen on purpose.
    [TestCase("Bnny", null)]
    [TestCase("SlimeKing", "SlimeKing_Jump")]
    public void ViewTop_CoversEveryAnimation(string boss, string exception)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Boss/{boss}.prefab");
        float viewHeight = prefab.GetComponent<BossHealth>().ViewTop - prefab.transform.position.y;

        float highest = prefab.GetComponent<Animator>().runtimeAnimatorController.animationClips
            .Where(clip => clip.name != exception)
            .SelectMany(clip => AnimationUtility.GetObjectReferenceCurveBindings(clip)
                .SelectMany(binding => AnimationUtility.GetObjectReferenceCurve(clip, binding)))
            .Max(key => ((Sprite)key.value).vertices.Max(point => point.y)) * prefab.transform.localScale.y;

        Assert.GreaterOrEqual(viewHeight, highest);
        Assert.Less(viewHeight, highest + 0.5f, "the camera would move for nothing");
    }
}
