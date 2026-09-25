using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Opens and closes the stats window with its key.</summary>
public class StatsMenu : MonoBehaviour
{
    [SerializeField] private UiWindow window;

    private PlayerControls controls;

    private void Start()
    {
        controls = InputManager.Instance.Controls;
        controls.NavigateUI.OpenStatsMenu.performed += OnOpenPressed;
        controls.UI.CloseStatsMenu.performed += OnClosePressed;
    }

    private void OnDestroy()
    {
        if (controls != null)
        {
            controls.NavigateUI.OpenStatsMenu.performed -= OnOpenPressed;
            controls.UI.CloseStatsMenu.performed -= OnClosePressed;
        }
    }

    private void OnOpenPressed(InputAction.CallbackContext context)
    {
        window.Open();
    }

    private void OnClosePressed(InputAction.CallbackContext context)
    {
        window.Close();
    }
}
