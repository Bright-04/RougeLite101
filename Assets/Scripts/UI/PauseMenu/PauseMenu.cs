using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Resume, options, and the way out: from a run to the hub, from the hub to the main menu.</summary>
public class PauseMenu : MonoBehaviour
{
    private const string HubScene = "GameHome";
    private const string MainMenuScene = "MainMenu";

    [SerializeField] private UiWindow window;
    [SerializeField] private UiWindow optionsWindow;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TMP_Text quitText;

    private InputAction openAction;

    private static bool IsInHub => SceneManager.GetActiveScene().name == HubScene;

    private void Start()
    {
        resumeButton.onClick.AddListener(window.Close);
        optionsButton.onClick.AddListener(optionsWindow.Open);
        quitButton.onClick.AddListener(Quit);

        openAction = InputManager.Instance.Controls.NavigateUI.OpenPauseMenu;
        openAction.performed += OnOpenPressed;
    }

    private void OnDestroy()
    {
        if (openAction != null)
        {
            openAction.performed -= OnOpenPressed;
        }
    }

    private void OnOpenPressed(InputAction.CallbackContext context)
    {
        if (RunResultController.Instance != null && RunResultController.Instance.IsRunFinished)
        {
            return;
        }

        quitText.text = IsInHub ? "Main menu" : "Leave run";
        window.Open();
    }

    public void Quit()
    {
        UiWindow.CloseAll();
        if (IsInHub)
        {
            AutoSaveManager.TrySaveActiveSceneState();
            GameManager.Instance.CleanupBeforeQuit();
            SceneManager.LoadScene(MainMenuScene);
        }
        else
        {
            HubReturn.Go();
        }
    }
}
