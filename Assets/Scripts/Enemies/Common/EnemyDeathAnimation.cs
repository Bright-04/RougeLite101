using System.Collections;
using UnityEngine;

/// <summary>
/// Handles death animation for enemies: knockback + fade out.
/// </summary>
public class EnemyDeathAnimation : MonoBehaviour
{
    [Header("Death Animation Settings")]
    [SerializeField] private float deathKnockbackForce = 20f;
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private float deathDelay = 0.1f;
    [SerializeField] private bool disableAnimatorOnDeath = true;
    [SerializeField] private SpriteRenderer[] fadeRenderers;

    private SpriteRenderer[] resolvedFadeRenderers;
    private Rigidbody2D rb;
    private Collider2D[] colliders;
    private bool isDying;

    private void Awake()
    {
        resolvedFadeRenderers = fadeRenderers != null && fadeRenderers.Length > 0
            ? fadeRenderers
            : GetComponentsInChildren<SpriteRenderer>(true);
        rb = GetComponent<Rigidbody2D>();
        colliders = GetComponentsInChildren<Collider2D>(true);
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
        foreach (Collider2D col in colliders)
        {
            col.enabled = !col.isTrigger;
            col.excludeLayers = ~Walls.Layers;
        }

        StartCoroutine(DeathSequence(damageSource));
    }

    private IEnumerator DeathSequence(Transform damageSource)
    {
        if (rb != null && damageSource != null)
        {
            Vector2 knockbackDirection = (transform.position - damageSource.position).normalized;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(knockbackDirection * deathKnockbackForce, ForceMode2D.Impulse);
        }

        yield return new WaitForSeconds(deathDelay);

        float elapsedTime = 0f;
        Color[] startColors = new Color[resolvedFadeRenderers.Length];
        Color[] targetColors = new Color[resolvedFadeRenderers.Length];
        for (int i = 0; i < resolvedFadeRenderers.Length; i++)
        {
            SpriteRenderer fadeRenderer = resolvedFadeRenderers[i];
            if (fadeRenderer == null)
            {
                continue;
            }

            startColors[i] = fadeRenderer.color;
            targetColors[i] = new Color(startColors[i].r, startColors[i].g, startColors[i].b, 0f);
        }

        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeOutDuration;
            for (int i = 0; i < resolvedFadeRenderers.Length; i++)
            {
                SpriteRenderer fadeRenderer = resolvedFadeRenderers[i];
                if (fadeRenderer == null)
                {
                    continue;
                }

                fadeRenderer.color = Color.Lerp(startColors[i], targetColors[i], t);
            }

            if (rb != null)
            {
                rb.linearVelocity *= 0.95f;
            }

            yield return null;
        }

        for (int i = 0; i < resolvedFadeRenderers.Length; i++)
        {
            SpriteRenderer fadeRenderer = resolvedFadeRenderers[i];
            if (fadeRenderer == null)
            {
                continue;
            }

            fadeRenderer.color = targetColors[i];
        }

        Destroy(gameObject);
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
