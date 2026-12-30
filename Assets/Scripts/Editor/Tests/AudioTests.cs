using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioTests
{
    private static SoundLibrarySO Library => Resources.Load<AudioPlayer>("AudioPlayer").Library;

    [Test]
    public void EverySound_HasOneAudioFile()
    {
        CollectionAssert.AreEquivalent(Enum.GetValues(typeof(Sound)).Cast<Sound>().Where(sound => sound != Sound.None), Library.Sounds.Select(entry => entry.sound));
        Assert.IsEmpty(Library.Sounds.Where(entry => entry.clip == null || entry.volume <= 0f).Select(entry => entry.sound));
    }

    [Test]
    public void EveryMusic_HasOneAudioFile()
    {
        CollectionAssert.AreEquivalent(Enum.GetValues(typeof(Music)).Cast<Music>().Where(music => music != Music.None), Library.MusicPieces.Select(entry => entry.music));
        Assert.IsEmpty(Library.MusicPieces.Where(entry => entry.clip == null || entry.volume <= 0f).Select(entry => entry.music));
    }

    [Test]
    public void PlayerHurt_IsAlwaysHeard()
    {
        Assert.IsTrue(Library.Find(Sound.PlayerHurt).isImportant);
    }

    [Test]
    public void ManyHitsAtOnce_SoundLikeOne()
    {
        SoundLimiter limiter = new SoundLimiter();
        Assert.IsTrue(limiter.TryStart(Sound.Hit, 1f));
        Assert.IsFalse(limiter.TryStart(Sound.Hit, 1.01f));
        Assert.IsTrue(limiter.TryStart(Sound.EnemyDeath, 1.01f));
        Assert.IsTrue(limiter.TryStart(Sound.Hit, 1.1f));
    }

    [Test]
    public void EveryWeaponSpellAndShot_HasASound()
    {
        List<string> silent = LoadAll<WeaponHoldSO>().Where(hold => hold.AttackSound == Sound.None).Select(hold => hold.name).ToList();
        silent.AddRange(LoadAll<Spell>().Where(spell => spell.castSound == Sound.None).Select(spell => spell.name));
        silent.AddRange(Prefabs()
            .SelectMany(prefab => prefab.GetComponentsInChildren<EnemyProjectile>(true))
            .Where(shot => new SerializedObject(shot).FindProperty("launchSound").intValue == (int)Sound.None)
            .Select(shot => shot.name));
        Assert.IsEmpty(silent);
    }

    [Test]
    public void EveryTheme_HasItsOwnMusic()
    {
        Music[] music = LoadAll<ThemeSO>().Select(theme => theme.music).ToArray();
        CollectionAssert.DoesNotContain(music, Music.None);
        CollectionAssert.AllItemsAreUnique(music);
    }

    [Test]
    public void EveryButton_Clicks()
    {
        IEnumerable<Button> buttons = Prefabs().SelectMany(prefab => prefab.GetComponentsInChildren<Button>(true));
        Assert.IsEmpty(SilentIn(buttons));
    }

    [TestCase("MainMenu", 1)]
    [TestCase("GameHome", 1)]
    [TestCase("RunResultScene", 1)]
    [TestCase("Dungeon", 0)]
    public void Scene_HasMusicAndClickingButtons(string sceneName, int musicCount)
    {
        Scene scene = EditorSceneManager.OpenPreviewScene($"Assets/Scenes/{sceneName}.unity");
        try
        {
            GameObject[] roots = scene.GetRootGameObjects();
            Assert.AreEqual(musicCount, roots.Sum(root => root.GetComponentsInChildren<SceneMusic>(true).Length));
            Assert.IsEmpty(SilentIn(roots.SelectMany(root => root.GetComponentsInChildren<Button>(true))));
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    private static string[] SilentIn(IEnumerable<Button> buttons)
    {
        return buttons.Where(button => button.GetComponent<ButtonSound>() == null).Select(button => $"{button.transform.root.name}/{button.name}").ToArray();
    }

    private static IEnumerable<GameObject> Prefabs()
    {
        return AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<GameObject>);
    }

    private static T[] LoadAll<T>() where T : ScriptableObject
    {
        return AssetDatabase.FindAssets("t:" + typeof(T).Name)
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<T>)
            .ToArray();
    }
}
