using System.Collections;
using UnityEngine;

/// <summary>Pushes a body away from a hit. Other movement waits until it is over.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Knockback : MonoBehaviour
{
    // Faster bodies could pass through thin walls.
    private const float MaxSpeed = 20f;

    [SerializeField] private float knockBackTime = .2f;

    private Rigidbody2D body;
    private Coroutine routine;

    public bool gettingKnockedBack { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void GetKnockedBack(Transform damageSource, float speed)
    {
        ResetState();

        Vector2 direction = (transform.position - damageSource.position).normalized;
        body.linearVelocity = direction * Mathf.Min(speed, MaxSpeed);
        gettingKnockedBack = true;
        routine = StartCoroutine(EndLater());
    }

    public void ResetState()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        body.linearVelocity = Vector2.zero;
        gettingKnockedBack = false;
    }

    private IEnumerator EndLater()
    {
        yield return new WaitForSeconds(knockBackTime);
        routine = null;
        ResetState();
    }
}
