using UnityEngine;

/// <summary>
/// Keeps the player, the UI and the managers alive between scenes. Every scene brings its own copies, so it can be
/// started alone. When a scene is loaded into a running game, its copies are destroyed here.
/// </summary>
public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject[] persistentObject;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyEverything();
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        foreach (GameObject persistent in persistentObject)
        {
            DontDestroyOnLoad(persistent);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>Ends the game that is running. The main menu then starts from nothing.</summary>
    public void DestroyEverything()
    {
        foreach (GameObject persistent in persistentObject)
        {
            Destroy(persistent);
        }

        Destroy(gameObject);
    }
}
