using System.Collections;
using UnityEngine;

/// <summary>The end of an enemy: it is pushed away, falls, lies there for a moment and fades out.</summary>
public class EnemyDeathAnimation : MonoBehaviour
{
    // The push works freely for this long. Then the body slows down.
    private const float FreeSlideTime = 0.1f;
    private const float SlideDamping = 3f;

    [SerializeField] private float deathKnockbackForce = 20f;

    [Header("Fall")]
    [Tooltip("Shown one after the other. Leave empty if the enemy's animator plays the death.")]
    [SerializeField] private Sprite[] fallFrames;
    [SerializeField, Min(0.01f)] private float fallTime = 0.5f;
    [Tooltip("For flying enemies: units from the body down to its shadow.")]
    [SerializeField, Min(0f)] private float fallHeight;
    [Tooltip("Pictures that the frames already contain, such as a bow.")]
    [SerializeField] private SpriteRenderer[] drawnInFrames;

    [Header("Fade")]
    [Tooltip("Seconds the body lies there. Without frames this is also the time for the animator.")]
    [SerializeField] private float deathDelay = 0.1f;
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private bool disableAnimatorOnDeath = true;
    [Tooltip("Empty fades every picture.")]
    [SerializeField] private SpriteRenderer[] fadeRenderers;

    private Rigidbody2D rb;
    private bool isDying;

    public bool HasFall => fallFrames != null && fallFrames.Length > 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (fadeRenderers == null || fadeRenderers.Length == 0)
        {
            fadeRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        }
    }

    public void PlayDeathAnimation(Transform damageSource)
    {
        if (isDying)
        {
            return;
        }

        isDying = true;
        DisableEnemyBehavior();

        // Nothing touches the body any more, except the walls that stop it.
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>(true))
        {
            col.enabled = !col.isTrigger;
            col.excludeLayers = ~Walls.Layers;
        }

        PushAwayFrom(damageSource);
        StartCoroutine(SlowDown());
        StartCoroutine(FallAndFade());
    }

    private void PushAwayFrom(Transform damageSource)
    {
        if (rb != null && damageSource != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce((transform.position - damageSource.position).normalized * deathKnockbackForce, ForceMode2D.Impulse);
        }
    }

    private IEnumerator SlowDown()
    {
        yield return new WaitForSeconds(FreeSlideTime);
        while (rb != null)
        {
            rb.linearVelocity *= Mathf.Exp(-SlideDamping * Time.deltaTime);
            yield return null;
        }
    }

    private IEnumerator FallAndFade()
    {
        if (HasFall)
        {
            yield return Fall();
        }

        yield return new WaitForSeconds(deathDelay);
        yield return Fade();
        Destroy(gameObject);
    }

    private IEnumerator Fall()
    {
        foreach (SpriteRenderer part in drawnInFrames)
        {
            part.enabled = false;
        }

        BodyPicture body = BodyPicture.Of(this);
        for (float time = 0f; time < fallTime; time += Time.deltaTime)
        {
            float progress = time / fallTime;
            body.Renderer.sprite = fallFrames[(int)(progress * fallFrames.Length)];
            body.Drop = fallHeight * progress * progress;
            yield return null;
        }

        body.Renderer.sprite = fallFrames[fallFrames.Length - 1];
        body.Drop = fallHeight;
    }

    private IEnumerator Fade()
    {
        float[] alphas = System.Array.ConvertAll(fadeRenderers, picture => picture != null ? picture.color.a : 0f);
        for (float time = 0f; time < fadeOutDuration; time += Time.deltaTime)
        {
            for (int i = 0; i < fadeRenderers.Length; i++)
            {
                if (fadeRenderers[i] != null)
                {
                    Color color = fadeRenderers[i].color;
                    color.a = alphas[i] * (1f - time / fadeOutDuration);
                    fadeRenderers[i].color = color;
                }
            }

            yield return null;
        }
    }

    private void DisableEnemyBehavior()
    {
        foreach (IEnemyBehaviour behaviour in GetComponentsInChildren<IEnemyBehaviour>(true))
        {
            // Disabling a script does not stop its coroutines, so an attack could still go off.
            MonoBehaviour script = (MonoBehaviour)behaviour;
            script.StopAllCoroutines();
            script.enabled = false;
        }

        Animator animator = GetComponent<Animator>();
        if (animator && disableAnimatorOnDeath)
        {
            animator.enabled = false;
        }
    }
}
