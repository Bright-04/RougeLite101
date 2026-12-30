using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class PlayerDeathTests
{
    private GameObject player;
    private PlayerStats stats;

    [SetUp]
    public void SetUp()
    {
        player = new GameObject("Player");
        stats = TestPlayer.AddTo(player);
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(player);

    [Test]
    public void LastHit_TellsOnce_ThatThePlayerDied()
    {
        int deaths = 0;
        stats.Died += () => deaths++;

        stats.TakeDamage(1000f);
        stats.TakeDamage(1000f);

        Assert.IsTrue(stats.IsDead);
        Assert.AreEqual(1, deaths);
    }

    [Test]
    public void OnlyADeadPlayer_IsRevived()
    {
        int revivals = 0;
        stats.Revived += () => revivals++;

        stats.RestoreForHub();
        Assert.AreEqual(0, revivals);

        stats.TakeDamage(1000f);
        stats.RestoreForHub();
        Assert.AreEqual(1, revivals);
        Assert.IsFalse(stats.IsDead);
    }

    [Test]
    public void Prefab_FallsBeforeTheLoseScreen()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Scenes Management/Player.prefab");
        var death = new SerializedObject(prefab.GetComponent<PlayerDeath>());
        var controller = (AnimatorController)prefab.GetComponent<Animator>().runtimeAnimatorController;
        AnimatorState fall = controller.layers[0].stateMachine.states.Select(child => child.state).Single(state => state.name == "Death");

        Assert.IsNotNull(death.FindProperty("weaponHolder").objectReferenceValue);
        Assert.IsFalse(((AnimationClip)fall.motion).isLooping);
        Assert.Greater(death.FindProperty("duration").floatValue, fall.motion.averageDuration + 0.5f);
        Assert.IsTrue(controller.parameters.Any(parameter => parameter.name == "Dead"));
    }
}
