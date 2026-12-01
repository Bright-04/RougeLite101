using UnityEngine;

/// <summary>The music of a scene. In the dungeon the theme of the floor chooses it instead.</summary>
public class SceneMusic : MonoBehaviour
{
    [Tooltip("None lets the music end.")]
    [SerializeField] private Music music;

    private void Start()
    {
        AudioPlayer.PlayMusic(music);
    }
}
