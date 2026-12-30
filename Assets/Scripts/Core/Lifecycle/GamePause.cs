using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The only place that stops or resumes game time. Each menu requests a pause for itself,
/// and time runs again once every request has been released.
/// </summary>
public static class GamePause
{
    private static readonly HashSet<object> owners = new HashSet<object>();

    private static bool isFrozen;

    public static bool IsPaused => owners.Count > 0;

    /// <summary>A freeze of a moment that gives a hard hit weight. A pause always wins over it.</summary>
    public static bool IsFrozen
    {
        get => isFrozen;
        set
        {
            isFrozen = value;
            Apply();
        }
    }

    public static void Request(object owner)
    {
        owners.Add(owner);
        Apply();
    }

    public static void Release(object owner)
    {
        owners.Remove(owner);
        Apply();
    }

    public static void Clear()
    {
        owners.Clear();
        isFrozen = false;
        Apply();
    }

    private static void Apply()
    {
        Time.timeScale = IsPaused || isFrozen ? 0f : 1f;
    }

    // A menu can be destroyed by a scene change before it releases its request.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ClearOnSceneChange()
    {
        Clear();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single)
        {
            Clear();
        }
    }
}
