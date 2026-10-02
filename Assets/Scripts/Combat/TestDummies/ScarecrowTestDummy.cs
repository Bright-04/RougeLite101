using System.Collections;
using RougeLite.Combat.Damage;
using UnityEngine;

/// <summary>Something in the hub to try weapons and spells on. It never breaks.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public sealed class ScarecrowTestDummy : MonoBehaviour, IDamageable
{
    [SerializeField, Min(0f)] private float flashDuration = 0.1f;
    [SerializeField] private Color flashColor = new Color(1f, 0.65f, 0.65f, 1f);

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    public bool TakeDamage(int damage)
    {
        StopAllCoroutines();
        StartCoroutine(Flash());
        return true;
    }

    private IEnumerator Flash()
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }
}
