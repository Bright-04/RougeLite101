using UnityEngine;

using UnityEngine.SceneManagement;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    public PlayerControls Controls { get; private set; }

    private bool uiActive = false;
    public bool IsUIActive() => uiActive;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Controls = new PlayerControls();
            EnableGameplayMaps();
        }
        else
        {
            Destroy(gameObject);
        }


    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            // Properly disable all input actions before destroying
            if (Controls != null)
            {
                Controls.Movement.Disable();
                Controls.Combat.Disable();
                Controls.NavigateUI.Disable();
                Controls.UI.Disable();
                Controls.Dispose();
            }
            
            Instance = null;
        }
    }
    public void EnableUIMap()
    {
        uiActive = true;
        StopGameplay();
        Controls.UI.Enable();
    }

    /// <summary>Turns off walking, fighting and opening of menus until DisableUIMap or the next scene.</summary>
    public void StopGameplay()
    {
        Controls.Movement.Disable();
        Controls.Combat.Disable();
        Controls.NavigateUI.Disable();
    }

    public void DisableUIMap()
    {
        uiActive = false;    

        EnableGameplayMaps();
    }

    private void EnableGameplayMaps()
    {
        Controls.Movement.Enable();
        Controls.Combat.Enable();
        Controls.NavigateUI.Enable();

        Controls.UI.Disable();
    }

}
