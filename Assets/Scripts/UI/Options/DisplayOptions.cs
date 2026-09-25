using UnityEngine;
using UnityEngine.UI;

/// <summary>Options for the screen. Unity itself remembers the full screen setting.</summary>
public class DisplayOptions : MonoBehaviour
{
    [SerializeField] private Toggle fullScreenToggle;

    private void Awake()
    {
        fullScreenToggle.onValueChanged.AddListener(SetFullScreen);
    }

    private void OnEnable()
    {
        fullScreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }

    private static void SetFullScreen(bool isFullScreen)
    {
        if (isFullScreen)
        {
            Resolution screen = Screen.currentResolution;
            Screen.SetResolution(screen.width, screen.height, FullScreenMode.FullScreenWindow);
        }
        else
        {
            Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
        }
    }
}
