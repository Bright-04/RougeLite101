using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class BossTests
{
    private const string MarkPath = "Assets/Prefabs/Boss/SlimeKing_LandingMark.prefab";

    [TestCase("SlimeKing")]
    [TestCase("Bnny")]
    public void EveryAttack_HasItsPrefab(string prefabName)
    {
        SerializedProperty field = new SerializedObject(LoadBoss(prefabName)).GetIterator();
        while (field.NextVisible(true))
        {
            if (field.propertyType == SerializedPropertyType.ObjectReference)
            {
                Assert.IsNotNull(field.objectReferenceValue, $"{prefabName}: {field.name}");
            }
        }
    }

    [TestCase("SlimeKing")]
    [TestCase("Bnny")]
    public void AttackPictures_StartAtOnce(string prefabName)
    {
        AnimatorController controller = (AnimatorController)LoadBoss(prefabName).GetComponent<Animator>().runtimeAnimatorController;
        foreach (AnimatorStateTransition transition in controller.layers[0].stateMachine.anyStateTransitions)
        {
            Assert.AreEqual(0f, transition.duration, transition.destinationState.name);
        }
    }

    [Test]
    public void Bnny_StandsOnItsFeet_AndReachesThePlayerFromBehind()
    {
        BossAI bnny = LoadBoss("Bnny");
        SerializedObject values = new SerializedObject(bnny);
        (Vector2 center, float radius) = SpawnRules.BodyOf(bnny.gameObject);
        Bounds picture = BodyPicture.Of(bnny.transform).Renderer.sprite.bounds;
        float feet = picture.min.y * bnny.transform.localScale.y;

        Assert.AreEqual(feet, center.y, 0.6f, "The solid body is not at the feet.");
        Assert.Less(radius, 1f, "A large body does not fit next to the player.");
        Assert.Greater(values.FindProperty("slashRadius").floatValue, values.FindProperty("behindDistance").floatValue + 0.5f);
    }

    [Test]
    public void Landing_HurtsInsideTheMark_AndNotBesideIt()
    {
        LandingMark mark = Object.Instantiate(AssetDatabase.LoadAssetAtPath<LandingMark>(MarkPath), Vector3.zero, Quaternion.identity);
        try
        {
            mark.Follow(5f, 2f);
            Vector2 size = mark.GetComponent<SpriteRenderer>().bounds.size;

            Assert.AreEqual(5f, size.x, 0.01f);
            Assert.IsTrue(mark.Covers(Vector2.zero, 0.3f));
            Assert.IsTrue(mark.Covers(new Vector2(2.7f, 0f), 0.3f));
            Assert.IsFalse(mark.Covers(new Vector2(2.9f, 0f), 0.3f));
            Assert.IsFalse(mark.Covers(new Vector2(0f, size.y / 2f + 0.4f), 0.3f));
        }
        finally
        {
            Object.DestroyImmediate(mark.gameObject);
        }
    }

    private static BossAI LoadBoss(string prefabName)
    {
        return AssetDatabase.LoadAssetAtPath<BossAI>($"Assets/Prefabs/Boss/{prefabName}.prefab");
    }
}
