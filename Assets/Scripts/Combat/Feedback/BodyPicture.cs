using UnityEngine;

/// <summary>
/// The drawn body of a character, on its own object below the character.
/// So it can change its shape without changing the colliders.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class BodyPicture : MonoBehaviour
{
    private const float MaxSquash = 0.35f;

    [Tooltip("Height of the drawn feet above the pivot. They stay on the floor when the body changes its shape.")]
    [SerializeField] private float feetHeight;

    private SpriteRenderer spriteRenderer;
    private Vector3? restPosition;
    private Spring squash = new Spring(5f, 0.4f);

    public SpriteRenderer Renderer
    {
        get
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            return spriteRenderer;
        }
    }

    /// <summary>How far the body has fallen from its normal height, in units.</summary>
    public float Drop { get; set; }

    public static BodyPicture Of(Component character)
    {
        return character.GetComponentInChildren<BodyPicture>(true);
    }

    /// <summary>Pushes the body out of shape, from where it swings back.</summary>
    /// <param name="size">Above 0 it gets flat and wide, below 0 tall and narrow. 0.2 is 20 percent.</param>
    public void Squash(float size)
    {
        squash.Punch(size);
    }

    /// <summary>Shows the body flat and wide (above 0) or tall and narrow (below 0).</summary>
    public void SetShape(float flatness)
    {
        restPosition ??= transform.localPosition;
        flatness = Mathf.Clamp(flatness, -MaxSquash, MaxSquash);
        float height = 1f - flatness;
        transform.localScale = new Vector3(1f + flatness, height, 1f);
        float drop = Drop != 0f ? Drop / transform.parent.lossyScale.y : 0f;
        transform.localPosition = restPosition.Value + Vector3.up * (feetHeight * (1f - height) - drop);
    }

    // Uses real time, so the body is out of shape while a hit stops the game.
    private void LateUpdate()
    {
        squash.Step(Time.unscaledDeltaTime);
        SetShape(squash.Value);
    }

    private void OnDisable()
    {
        squash.Stop();
        SetShape(0f);
    }
}
