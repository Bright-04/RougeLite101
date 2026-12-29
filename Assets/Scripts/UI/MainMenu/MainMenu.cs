using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private UiWindow optionsWindow;
    [SerializeField] private Button playButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        playButton.onClick.AddListener(Play);
        optionsButton.onClick.AddListener(optionsWindow.Open);
        quitButton.onClick.AddListener(Application.Quit);
        GamepadFocus.UseScreen(playButton);
    }

    private static void Play()
    {
        SceneManager.LoadScene("GameHome");
    }
}
