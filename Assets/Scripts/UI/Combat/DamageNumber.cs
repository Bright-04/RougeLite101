using TMPro;
using UnityEngine;

/// <summary>A number that rises from a hit and fades out.</summary>
public class DamageNumber : MonoBehaviour
{
    private const float Lifetime = 0.6f;
    private const float RiseHeight = 0.7f;
    private const float FadeStart = 0.6f;

    [SerializeField] private TMP_Text text;

    private Vector3 start;
    private float age;

    /// <param name="scale">1 for a normal hit.</param>
    public void Show(string number, Color color, float scale, Vector3 worldPosition)
    {
        text.text = number;
        text.color = color;
        transform.localScale = Vector3.one * scale;
        start = worldPosition;
        age = 0f;
        gameObject.SetActive(true);
        LateUpdate();
    }

    private void LateUpdate()
    {
        age += Time.deltaTime;
        float progress = Mathf.Clamp01(age / Lifetime);
        if (progress >= 1f || Camera.main == null)
        {
            gameObject.SetActive(false);
            return;
        }

        // Fast at first, then slower.
        float height = RiseHeight * (1f - (1f - progress) * (1f - progress));
        transform.position = (Vector2)Camera.main.WorldToScreenPoint(start + Vector3.up * height);
        text.alpha = 1f - Mathf.InverseLerp(FadeStart, 1f, progress);
    }
}
