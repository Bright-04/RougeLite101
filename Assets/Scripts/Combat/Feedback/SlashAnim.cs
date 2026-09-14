using UnityEngine;

/// <summary>The arc that follows a swing. It fades out and goes back to its pool.</summary>
public class SlashAnim : MonoBehaviour
{
    // The arc in the picture is this far from its center, in units.
    private const float PictureRadius = 1.6f;

    [SerializeField] private float lifetime = 0.18f;
    [SerializeField] private float playbackSpeed = 6f;

    private SlashEffectPool pool;
    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private float age;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    public void Initialize(SlashEffectPool owner)
    {
        pool = owner;
    }

    /// <summary>Draws the arc around its position.</summary>
    /// <param name="angle">Direction of the attack in degrees.</param>
    /// <param name="radius">Distance of the arc from the player, in units.</param>
    /// <param name="isTurnedOver">The arc then runs against the clock.</param>
    public void Play(float angle, float radius, bool isTurnedOver)
    {
        age = 0f;
        float size = radius / PictureRadius;
        Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        transform.localScale = new Vector3(size / parentScale.x, size / parentScale.y, 1f);
        spriteRenderer.flipY = isTurnedOver;
        spriteRenderer.color = baseColor;
        GetComponent<Animator>().speed = playbackSpeed;
    }

    private void Update()
    {
        age += Time.deltaTime;
        Color color = baseColor;
        color.a = baseColor.a * Mathf.Clamp01(1f - age / lifetime);
        spriteRenderer.color = color;

        if (age >= lifetime)
        {
            DestroySelf();
        }
    }

    // The last frame of the animation calls this too.
    public void DestroySelf()
    {
        if (!gameObject.activeSelf)
        {
            return;
        }

        if (pool != null)
        {
            pool.Release(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
