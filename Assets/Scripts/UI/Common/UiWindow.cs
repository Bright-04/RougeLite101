using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// A window over the game. While one is open the game is paused and only menus get input.
/// Escape, or B on a gamepad, closes the window that was opened last.
/// </summary>
public class UiWindow : MonoBehaviour
{
    private static readonly List<UiWindow> OpenWindows = new List<UiWindow>();
    private static int lastChangeFrame;

    [Tooltip("What is shown while the window is open.")]
    [SerializeField] private GameObject content;
    [Tooltip("Optional.")]
    [SerializeField] private Button closeButton;

    public static bool IsAnyOpen => OpenWindows.Count > 0;

    /// <summary>The window that was opened last, or null.</summary>
    public static UiWindow Top => IsAnyOpen ? OpenWindows[OpenWindows.Count - 1] : null;

    public Button CloseButton => closeButton;

    public bool IsOpen { get; private set; }

    public event Action Closed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ForgetOpenWindows()
    {
        OpenWindows.Clear();
        lastChangeFrame = 0;
    }

    public static void CloseAll()
    {
        while (OpenWindows.Count > 0)
        {
            OpenWindows[OpenWindows.Count - 1].Close();
        }
    }

    private void Awake()
    {
        if (!IsOpen)
        {
            content.SetActive(false);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Close);
        }
    }

    private void OnDisable()
    {
        Close();
    }

    private void Update()
    {
        // One press must not close two windows, or close the window that it has just opened.
        if (Top != this || Time.frameCount == lastChangeFrame)
        {
            return;
        }

        Gamepad pad = Gamepad.current;
        bool isEscapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool isMenuPressed = pad != null && pad.startButton.wasPressedThisFrame;
        bool isBackPressed = pad != null && pad.buttonEast.wasPressedThisFrame;
        if (isEscapePressed || isMenuPressed || (isBackPressed && !GamepadFocus.ReturnToItem()))
        {
            Close();
        }
    }

    public void Open()
    {
        if (IsOpen)
        {
            return;
        }

        IsOpen = true;
        lastChangeFrame = Time.frameCount;
        OpenWindows.Add(this);
        content.SetActive(true);
        GamePause.Request(this);
        if (InputManager.Instance != null)
        {
            InputManager.Instance.EnableUIMap();
        }
    }

    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        IsOpen = false;
        lastChangeFrame = Time.frameCount;
        OpenWindows.Remove(this);
        content.SetActive(false);
        GamePause.Release(this);
        if (!IsAnyOpen && InputManager.Instance != null)
        {
            InputManager.Instance.DisableUIMap();
        }

        Closed?.Invoke();
    }
}
