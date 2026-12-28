using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>The way from the hub into a run.</summary>
public class DungeonEnter : MonoBehaviour, IInteractable
{
    [SerializeField] private string changeSceneName;

    public void Interact(GameObject interactor)
    {
        AutoSaveManager.SaveNow();
        SceneManager.LoadScene(changeSceneName);
    }

    public string GetInteractionText(GameObject interactor)
    {
        return $"{ActiveInput.InteractKey} Enter Dungeon";
    }
}
