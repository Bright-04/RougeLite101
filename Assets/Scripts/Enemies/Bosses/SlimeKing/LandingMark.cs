using UnityEngine;

/// <summary>The shadow under the jumping Slime King. It follows the player and shows exactly where the landing hurts.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class LandingMark : MonoBehaviour
{
    private Vector2 halfSize;
    private float bodyRadius;
    private bool isLocked;

    /// <param name="width">Width of the area in which the landing hurts.</param>
    /// <param name="kingRadius">The mark only goes where a body of this size fits.</param>
    public void Follow(float width, float kingRadius)
    {
        Vector2 picture = GetComponent<SpriteRenderer>().sprite.bounds.size;
        float scale = width / picture.x;
        transform.localScale = new Vector3(scale, scale, 1f);
        halfSize = picture * (scale * 0.5f);
        bodyRadius = kingRadius;
        Update();
    }

    /// <summary>Stays where it is, so the player can run away.</summary>
    public void Lock()
    {
        isLocked = true;
    }

    /// <summary>True for a round body that touches the mark.</summary>
    public bool Covers(Vector2 point, float radius)
    {
        Vector2 distance = point - (Vector2)transform.position;
        return new Vector2(distance.x / (halfSize.x + radius), distance.y / (halfSize.y + radius)).sqrMagnitude <= 1f;
    }

    private void Update()
    {
        if (!isLocked && PlayerMovement.Instance != null)
        {
            transform.position = FloorNavigation.NearestFreePlace(PlayerMovement.Instance.Body.bounds.center, bodyRadius);
        }
    }
}
