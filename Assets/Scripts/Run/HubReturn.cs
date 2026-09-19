using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>The one way from a run back to the hub.</summary>
public static class HubReturn
{
    private const string HubScene = "GameHome";

    /// <summary>Where the player stands in the hub after a run.</summary>
    public static readonly Vector2 SpawnPosition = new Vector2(0f, 9f);

    public static void Go()
    {
        AutoSaveManager.TrySaveActiveSceneState();

        PlayerStats player = Object.FindAnyObjectByType<PlayerStats>();
        if (player != null)
        {
            Prepare(player);
        }

        SceneManager.LoadScene(HubScene);
    }

    /// <summary>Heals the player, ends all blessings and puts them at the hub's spawn.</summary>
    public static void Prepare(PlayerStats player)
    {
        player.RestoreForHub();
        player.transform.position = SpawnPosition;

        if (player.TryGetComponent(out Rigidbody2D body))
        {
            body.linearVelocity = Vector2.zero;
            body.position = SpawnPosition;
        }
    }
}
