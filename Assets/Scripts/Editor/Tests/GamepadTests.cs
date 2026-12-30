using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GamepadTests
{
    private static readonly Vector2 Origin = new Vector2(2f, 1f);

    [Test]
    public void EveryPlayerAction_HasAGamepadButtonOfItsOwn()
    {
        PlayerControls controls = new PlayerControls();
        try
        {
            InputAction[] actions = controls.asset.actionMaps.Where(map => map.name != "UI").SelectMany(map => map.actions).ToArray();
            string[][] buttons = actions
                .Select(action => action.bindings.Select(binding => binding.path).Where(path => path.StartsWith("<Gamepad>")).ToArray())
                .ToArray();

            CollectionAssert.IsEmpty(actions.Where((_, i) => buttons[i].Length == 0).Select(action => action.name));
            CollectionAssert.AllItemsAreUnique(buttons.SelectMany(paths => paths));
        }
        finally
        {
            Object.DestroyImmediate(controls.asset);
        }
    }

    [Test]
    public void StickAim_ChoosesTheNearestEnemyInItsDirection()
    {
        Vector2 near = Origin + new Vector2(3f, 0.5f);
        Vector2 far = Origin + new Vector2(6f, 0f);
        Vector2 aside = Origin + new Vector2(1f, 2f);
        Vector2 behind = Origin + Vector2.left;

        Assert.AreEqual(near, StickAim.Choose(Origin, Vector2.right, new[] { far, aside, near, behind }));
    }

    [Test]
    public void StickAim_WithoutAnEnemyInReach_AimsStraightAhead()
    {
        Vector2 tooFar = Origin + Vector2.up * 20f;

        Vector2 target = StickAim.Choose(Origin, Vector2.up, new[] { tooFar });

        Assert.AreEqual(Origin.x, target.x, 0.001f);
        Assert.That(target.y - Origin.y, Is.InRange(1f, 8f));
    }

    [Test]
    public void EveryButtonAndSlider_CanBeReachedWithTheGamepad()
    {
        string[] unreachable = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/UI" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .SelectMany(path => AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<Selectable>(true))
            .Where(selectable => selectable.navigation.mode == Navigation.Mode.None)
            .Select(selectable => selectable.name)
            .ToArray();

        CollectionAssert.IsEmpty(unreachable);
    }
}
