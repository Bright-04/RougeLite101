using UnityEngine;
using UnityEngine.UI;

/// <summary>Options for the screen. Unity itself remembers the full screen setting.</summary>
public class DisplayOptions : MonoBehaviour
{
    [SerializeField] private Toggle fullScreenToggle;
    [SerializeField] private Toggle screenShakeToggle;

    private void Awake()
    {
        fullScreenToggle.onValueChanged.AddListener(SetFullScreen);
        screenShakeToggle.onValueChanged.AddListener(isOn => CameraFollow.IsShakeOn = isOn);
    }

    private void OnEnable()
    {
        fullScreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
        screenShakeToggle.SetIsOnWithoutNotify(CameraFollow.IsShakeOn);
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
