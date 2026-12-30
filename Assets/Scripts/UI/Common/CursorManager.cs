using UnityEngine;

/// <summary>Shows the game's own mouse pointer.</summary>
public class CursorManager : MonoBehaviour
{
    [SerializeField] private Texture2D cursorTexture;
    [Tooltip("The point of the picture that clicks, in pixels from its top left corner.")]
    [SerializeField] private Vector2 hotspot = Vector2.zero;

    private void Start()
    {
        Cursor.SetCursor(cursorTexture, hotspot, CursorMode.Auto);
    }
}
