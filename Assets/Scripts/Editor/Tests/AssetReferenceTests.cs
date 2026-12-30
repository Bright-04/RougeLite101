using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Finds scripts and references that were lost, for example after a file was deleted.</summary>
public class AssetReferenceTests
{
    [Test]
    public void PrefabsHaveNoMissingScriptsOrReferences()
    {
        var faults = new List<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Check(AssetDatabase.LoadAssetAtPath<GameObject>(path), path, faults);
        }

        Assert.IsEmpty(faults, string.Join("\n", faults));
    }

    [Test]
    public void DataAssetsHaveNoMissingReferences()
    {
        var faults = new List<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/Data", "Assets/ScriptableObjects" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            ScriptableObject asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            if (asset == null) faults.Add($"{path}: missing script");
            else CheckReferences(asset, path, faults);
        }

        Assert.IsEmpty(faults, string.Join("\n", faults));
    }

    [Test]
    public void ScenesOfTheGameHaveNoMissingScriptsOrReferences()
    {
        var faults = new List<string>();

        foreach (EditorBuildSettingsScene entry in EditorBuildSettings.scenes.Where(scene => scene.enabled))
        {
            var scene = EditorSceneManager.OpenPreviewScene(entry.path);
            try
            {
                foreach (GameObject root in scene.GetRootGameObjects()) Check(root, entry.path, faults);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        Assert.IsEmpty(faults, string.Join("\n", faults));
    }

    private static void Check(GameObject root, string path, List<string> faults)
    {
        foreach (Transform part in root.GetComponentsInChildren<Transform>(true))
        {
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(part.gameObject) > 0)
            {
                faults.Add($"{path}: missing script on {part.name}");
            }
        }

        foreach (MonoBehaviour script in root.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (script != null) CheckReferences(script, $"{path}, {script.name}", faults);
        }
    }

    private static void CheckReferences(Object target, string place, List<string> faults)
    {
        SerializedProperty property = new SerializedObject(target).GetIterator();
        while (property.NextVisible(true))
        {
            if (property.propertyType == SerializedPropertyType.ObjectReference
                && property.objectReferenceValue == null
                && property.objectReferenceInstanceIDValue != 0)
            {
                faults.Add($"{place}: {target.GetType().Name}.{property.propertyPath} is missing");
            }
        }
    }
}
