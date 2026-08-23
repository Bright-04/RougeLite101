using System.Collections;
using UnityEngine;

/// <summary>A row of bars or plants across a corridor. They only show while the door is closed.</summary>
[RequireComponent(typeof(BoxCollider2D))]
public class RoomDoor : MonoBehaviour
{
    private const float FadeTime = 0.15f;
    private const int SortingOrder = -15;

    private BoxCollider2D blocker;
    private SpriteRenderer[] bars;
    private Coroutine fade;
    private float alpha;

    public bool IsClosed => blocker.enabled;

    public static RoomDoor Create(DoorPlan plan, Sprite barSprite, Transform parent)
    {
        GameObject instance = new GameObject("Door", typeof(BoxCollider2D), typeof(RoomDoor));
        instance.layer = LayerMask.NameToLayer(FloorPainter.WallLayer);
        instance.transform.SetParent(parent, false);
        instance.transform.position = plan.Area.center;
        instance.GetComponent<RoomDoor>().Init(plan, barSprite);
        return instance.GetComponent<RoomDoor>();
    }

    public void Close()
    {
        blocker.enabled = true;
        FadeTo(1f);
    }

    public void Open()
    {
        blocker.enabled = false;
        FadeTo(0f);
    }

    private void Init(DoorPlan plan, Sprite barSprite)
    {
        blocker = GetComponent<BoxCollider2D>();
        blocker.size = plan.Area.size;
        blocker.enabled = false;

        bars = new SpriteRenderer[plan.Area.width * plan.Area.height];
        int index = 0;
        foreach (Vector2Int cell in plan.Area.allPositionsWithin)
        {
            GameObject bar = new GameObject("Bar", typeof(SpriteRenderer));
            bar.transform.SetParent(transform, false);
            bar.transform.position = FloorGrid.CenterOf(cell);
            SpriteRenderer spriteRenderer = bar.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = barSprite;
            spriteRenderer.sortingOrder = SortingOrder;
            bars[index++] = spriteRenderer;
        }

        SetAlpha(0f);
    }

    private void FadeTo(float target)
    {
        if (fade != null)
        {
            StopCoroutine(fade);
        }

        fade = StartCoroutine(Fade(target));
    }

    private IEnumerator Fade(float target)
    {
        while (!Mathf.Approximately(alpha, target))
        {
            SetAlpha(Mathf.MoveTowards(alpha, target, Time.deltaTime / FadeTime));
            yield return null;
        }

        fade = null;
    }

    private void SetAlpha(float newAlpha)
    {
        alpha = newAlpha;
        foreach (SpriteRenderer bar in bars)
        {
            bar.color = new Color(1f, 1f, 1f, alpha);
            bar.enabled = alpha > 0f;
        }
    }
}
