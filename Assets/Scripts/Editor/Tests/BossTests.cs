using System.IO;
using System.Linq;
using System.Reflection;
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

    [TestCase("Forest", "SlimeKing")]
    [TestCase("DarkFantasy", "Bnny")]
    public void EveryTheme_HasItsOwnBoss(string themeName, string boss)
    {
        ThemeSO theme = AssetDatabase.LoadAssetAtPath<ThemeSO>($"Assets/ScriptableObjects/Themes/{themeName}.asset");
        CollectionAssert.AreEqual(new[] { boss }, theme.bosses.SelectMany(profile => profile.entries).Select(entry => entry.prefab.name));
    }

    [Test]
    public void Bnny_HurtsMostWithItsSlowestAttack()
    {
        SerializedObject values = new SerializedObject(LoadBoss("Bnny"));
        Assert.AreEqual(20f, values.FindProperty("slashDamage").floatValue);
        Assert.AreEqual(30f, ShotDamage(values, "bigSlashPrefab"));
        Assert.AreEqual(12f, ShotDamage(values, "fireballPrefab"));
    }

    [Test]
    public void Bnny_LeavesTimeToWalkAwayFromTheSlash()
    {
        const float reaction = 0.25f;
        const float walkingSpeed = 10f;
        SerializedObject values = new SerializedObject(LoadBoss("Bnny"));
        float windUp = values.FindProperty("slashWindUp").floatValue;

        // The longest way out leads past the boss.
        float way = values.FindProperty("behindDistance").floatValue + values.FindProperty("slashRadius").floatValue;
        Assert.GreaterOrEqual(windUp, reaction + way / walkingSpeed);

        AnimationClip clip = LoadBoss("Bnny").GetComponent<Animator>().runtimeAnimatorController.animationClips.Single(found => found.name == "Bnny_Slash");
        ObjectReferenceKeyframe[] pictures = AnimationUtility.GetObjectReferenceCurve(clip, AnimationUtility.GetObjectReferenceCurveBindings(clip).Single());
        float swing = pictures.First(key => key.value == pictures.Last().value).time;
        Assert.AreEqual(windUp, swing, 0.02f, "The picture of the swing must come with the hit.");
    }

    [Test]
    public void Bnny_AttacksFaster_BelowHalfHealth()
    {
        BossAI bnny = Object.Instantiate(LoadBoss("Bnny"));
        try
        {
            Object.DestroyImmediate(bnny.GetComponent<Flash>());
            BossHealth health = bnny.GetComponent<BossHealth>();
            WakeUp(typeof(EnemyHealth), health);
            WakeUp(typeof(BnnyAI), bnny);

            health.TakeDamage(health.MaxHealth / 2);
            Assert.AreEqual(2f, bnny.PauseBetweenAttacks);
            health.TakeDamage(1);
            Assert.AreEqual(1f, bnny.PauseBetweenAttacks);
        }
        finally
        {
            Object.DestroyImmediate(bnny.gameObject);
        }
    }

    [Test]
    public void Bnny_HasAnOutline_OnTheDarkFloor()
    {
        foreach (string path in Directory.GetFiles("Assets/Sprites/Monster/Boss/Bnny", "*.png"))
        {
            Texture2D picture = new Texture2D(2, 2);
            picture.LoadImage(File.ReadAllBytes(path));
            int width = picture.width;
            Color32[] pixels = picture.GetPixels32();
            Object.DestroyImmediate(picture);

            int bare = Enumerable.Range(0, pixels.Length - width)
                .Count(i => IsBlack(pixels[i]) && pixels[i + width].a == 0);
            Assert.AreEqual(0, bare, path);
        }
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

    private static float ShotDamage(SerializedObject boss, string field)
    {
        EnemyProjectile shot = (EnemyProjectile)boss.FindProperty(field).objectReferenceValue;
        return new SerializedObject(shot.GetComponent<EnemyHitbox>()).FindProperty("damage").floatValue;
    }

    private static bool IsBlack(Color32 color) => color.a == 255 && color.r + color.g + color.b == 0;

    private static void WakeUp(System.Type type, Component component)
    {
        type.GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(component, null);
    }

    private static BossAI LoadBoss(string prefabName)
    {
        return AssetDatabase.LoadAssetAtPath<BossAI>($"Assets/Prefabs/Boss/{prefabName}.prefab");
    }
}
