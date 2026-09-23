using TMPro;
using UnityEngine;

/// <summary>The sign above the thing the player can use.</summary>
public class InteractionPromptUI : MonoBehaviour
{
    private const float ScreenMargin = 0.12f;

    [SerializeField] private TMP_Text promptText;

    private Vector3 target;

    private void Awake()
    {
        Hide();
    }

    private void LateUpdate()
    {
        Place();
    }

    /// <param name="worldPosition">The sign stands on this point.</param>
    public void Show(string text, Vector3 worldPosition)
    {
        promptText.text = text;
        target = worldPosition;
        gameObject.SetActive(true);
        Place();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Place()
    {
        Camera view = Camera.main;
        if (view == null)
        {
            return;
        }

        Vector2 point = view.WorldToViewportPoint(target);
        point.x = Mathf.Clamp(point.x, ScreenMargin, 1f - ScreenMargin);
        point.y = Mathf.Clamp(point.y, ScreenMargin, 1f - ScreenMargin);
        transform.position = new Vector3(point.x * Screen.width, point.y * Screen.height);
    }
}
