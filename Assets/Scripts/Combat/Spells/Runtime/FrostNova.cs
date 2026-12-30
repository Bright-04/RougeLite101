using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>A ring of ice around the player. It hurts all enemies in it and slows those that are not bosses.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class FrostNova : MonoBehaviour, ISpellEffect
{
    [Tooltip("The largest ring in the picture shows this distance.")]
    [SerializeField] private float radius = 3f;
    [Tooltip("0.5 is half speed.")]
    [SerializeField, Range(0f, 1f)] private float slowdown = 0.5f;
    [SerializeField] private float slowSeconds = 2f;

    [Header("Look")]
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float secondsPerFrame = 0.05f;
    [Tooltip("Lies at the feet of slowed enemies.")]
    [SerializeField] private Sprite ice;

    public float Radius => radius;

    public void Cast(Vector2 aim, HitDamage damage)
    {
        foreach (EnemyHealth enemy in SpellArea.Strike(transform.position, radius, damage).OfType<EnemyHealth>())
        {
            if (!enemy.IsDead && !(enemy is BossHealth) && enemy.TryGetComponent(out EnemyMover mover))
            {
                Chill.Apply(mover, slowdown, slowSeconds, ice);
            }
        }

        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        SpriteRenderer picture = GetComponent<SpriteRenderer>();
        foreach (Sprite frame in frames)
        {
            picture.sprite = frame;
            yield return new WaitForSeconds(secondsPerFrame);
        }

        Destroy(gameObject);
    }
}
