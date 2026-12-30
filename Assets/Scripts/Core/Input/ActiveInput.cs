using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

/// <summary>Knows whether the player last used a gamepad, or keyboard and mouse.</summary>
public static class ActiveInput
{
    // A stick that is not touched, or a mouse on a shaking table, must not switch the device.
    private const float MinStick = 0.3f;
    private const float MinMouseMove = 3f;

    private static readonly GamepadButton[] Buttons = Enum.GetValues(typeof(GamepadButton)).Cast<GamepadButton>().Distinct().ToArray();

    public static bool IsGamepad { get; private set; }

    /// <summary>The key to press for using things, as it stands in texts.</summary>
    public static string InteractKey => IsGamepad ? "[A]" : "[F]";

    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void StartWatching()
    {
        IsGamepad = false;
        Changed = null;
        InputSystem.onAfterUpdate -= Check;
        InputSystem.onAfterUpdate += Check;
    }

    private static void Check()
    {
        // The editor has updates of its own, in which the devices have another state.
        if (InputState.currentUpdateType == InputUpdateType.Editor)
        {
            return;
        }

        bool isSwitching = IsGamepad ? Gamepad.current == null || IsKeyboardOrMouseUsed() : IsGamepadUsed();
        if (isSwitching)
        {
            IsGamepad = !IsGamepad;
            Changed?.Invoke();
        }
    }

    private static bool IsGamepadUsed()
    {
        Gamepad pad = Gamepad.current;
        return pad != null &&
            (pad.leftStick.ReadValue().magnitude > MinStick ||
             pad.rightStick.ReadValue().magnitude > MinStick ||
             Buttons.Any(button => pad[button].isPressed));
    }

    private static bool IsKeyboardOrMouseUsed()
    {
        Mouse mouse = Mouse.current;
        return (Keyboard.current != null && Keyboard.current.anyKey.isPressed) ||
            (mouse != null && (mouse.delta.ReadValue().magnitude > MinMouseMove || mouse.leftButton.isPressed || mouse.rightButton.isPressed));
    }
}
