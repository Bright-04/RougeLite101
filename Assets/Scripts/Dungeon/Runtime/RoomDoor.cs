using System.Collections;
using UnityEngine;

/// <summary>A row of bars or plants across a corridor. Open, only their stubs show.</summary>
[RequireComponent(typeof(BoxCollider2D))]
public class RoomDoor : MonoBehaviour
{
    private const float OpenHeight = 0.25f;
    private const float MoveTime = 0.15f;
    private const int SortingOrder = -15;

    private BoxCollider2D blocker;
    private Transform[] bars;
    private Coroutine movement;
    private float height;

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
        MoveTo(1f);
    }

    public void Open()
    {
        blocker.enabled = false;
        MoveTo(OpenHeight);
    }

    private void Init(DoorPlan plan, Sprite barSprite)
    {
        blocker = GetComponent<BoxCollider2D>();
        blocker.size = plan.Area.size;
        blocker.enabled = false;

        bars = new Transform[plan.Area.width * plan.Area.height];
        int index = 0;
        foreach (Vector2Int cell in plan.Area.allPositionsWithin)
        {
            GameObject bar = new GameObject("Bar", typeof(SpriteRenderer));
            bar.transform.SetParent(transform, false);
            bar.transform.position = FloorGrid.CenterOf(cell);
            SpriteRenderer spriteRenderer = bar.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = barSprite;
            spriteRenderer.sortingOrder = SortingOrder;
            bars[index++] = bar.transform;
        }

        SetHeight(OpenHeight);
    }

    private void MoveTo(float target)
    {
        if (movement != null)
        {
            StopCoroutine(movement);
        }

        movement = StartCoroutine(Move(target));
    }

    private IEnumerator Move(float target)
    {
        while (!Mathf.Approximately(height, target))
        {
            SetHeight(Mathf.MoveTowards(height, target, Time.deltaTime / MoveTime));
            yield return null;
        }

        movement = null;
    }

    // The bars grow out of the ground, so their lower edge stays where it is.
    private void SetHeight(float newHeight)
    {
        float moved = (newHeight - (height > 0f ? height : 1f)) * 0.5f;
        foreach (Transform bar in bars)
        {
            bar.localScale = new Vector3(1f, newHeight, 1f);
            bar.localPosition += new Vector3(0f, moved, 0f);
        }

        height = newHeight;
    }
}
