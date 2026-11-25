using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class SpellTests
{
    private static SpellCaster Caster =>
        AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Scenes Management/Player.prefab").GetComponentInChildren<SpellCaster>(true);

    [Test]
    public void Player_HasThreeDifferentSpells_ThatWork()
    {
        Assert.AreEqual(3, Caster.Spells.Distinct().Count());
        foreach (Spell spell in Caster.Spells)
        {
            Assert.IsNotNull(spell.icon, spell.name);
            Assert.IsNotNull(spell.spellPrefab.GetComponent<ISpellEffect>(), spell.name);
            Assert.Greater(spell.manaCost, 0f, spell.name);
            Assert.Greater(spell.cooldown, 0f, spell.name);
        }
    }

    [TestCase(0, 15)]
    [TestCase(1, 35)]
    [TestCase(2, 10)]
    public void NewPlayer_DoesTheWrittenDamage(int slot, int expected)
    {
        Assert.AreEqual(expected, PlayerDamage.Spell(Caster.Spells[slot].abilityPowerFactor, TestPlayer.CreateSheet()).Amount);
    }

    [Test]
    public void FrostNova_ShowsItsRealRange()
    {
        FrostNova nova = Caster.Spells.Select(spell => spell.spellPrefab.GetComponent<FrostNova>()).Single(found => found != null);
        SerializedProperty frames = new SerializedObject(nova).FindProperty("frames");
        Assert.Greater(frames.arraySize, 1);

        string path = AssetDatabase.GetAssetPath(frames.GetArrayElementAtIndex(0).objectReferenceValue);
        Texture2D picture = new Texture2D(2, 2);
        picture.LoadImage(System.IO.File.ReadAllBytes(path));
        int size = picture.height;
        int widest = Enumerable.Range(0, picture.width)
            .Where(x => Enumerable.Range(0, size).Any(y => picture.GetPixel(x, y).a > 0f))
            .Max(x => Mathf.CeilToInt(Mathf.Abs(x % size + 0.5f - size / 2f)));
        Object.DestroyImmediate(picture);

        Assert.AreEqual(nova.Radius, widest / 16f, 0.1f);
    }

    [TestCase("Bat")]
    [TestCase("Enemies/Slime_Forest")]
    [TestCase("Enemies/SkeletonMage")]
    public void Ice_LiesAtTheFeet_InTheSameSizeForEveryEnemy(string enemyName)
    {
        GameObject enemy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{enemyName}.prefab"));
        try
        {
            Chill.Apply(enemy.GetComponent<EnemyMover>(), 0.5f, 2f, null);
            Transform ice = enemy.transform.Find("Ice");
            Vector3 scale = ice.lossyScale;
            Assert.AreEqual(1f, scale.x, 0.01f);
            Assert.AreEqual(1f, scale.y, 0.01f);

            Transform shadow = enemy.transform.Find("Shadow");
            float ground = shadow != null
                ? shadow.GetComponent<SpriteRenderer>().bounds.max.y
                : enemy.transform.position.y + SpawnRules.BodyOf(enemy).center.y - 0.1f;
            Assert.Less(ice.position.y, ground);
        }
        finally
        {
            Object.DestroyImmediate(enemy);
        }
    }

    [Test]
    public void SlowedEnemy_MovesAtHalfSpeed()
    {
        GameObject enemy = new GameObject("TestEnemy", typeof(Rigidbody2D), typeof(EnemyMover));
        try
        {
            EnemyMover mover = enemy.GetComponent<EnemyMover>();
            float normal = mover.Speed;
            mover.Slowdown = 0.5f;
            Assert.AreEqual(normal * 0.5f, mover.Speed, 0.001f);
        }
        finally
        {
            Object.DestroyImmediate(enemy);
        }
    }
}
