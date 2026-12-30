using System.Collections;
using UnityEngine;

/// <summary>Shows that the player was hit: a red moment, then blinking while no other hit counts.</summary>
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(Animator))]
public class PlayerHurtLook : MonoBehaviour
{
    private static readonly int HurtParameter = Animator.StringToHash("Hurt");

    [Tooltip("How long the hit animation runs before the blinking starts.")]
    [SerializeField] private float blinkDelay = 0.2f;
    [SerializeField] private float blinkInterval = 0.08f;
    [SerializeField, Range(0f, 1f)] private float blinkAlpha = 0.45f;

    private PlayerStats stats;
    private Animator animator;
    private SpriteRenderer picture;
    private Coroutine blinking;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        animator = GetComponent<Animator>();
        picture = BodyPicture.Of(this).Renderer;
    }

    private void OnEnable()
    {
        PlayerStats.Hurt += OnHurt;
    }

    private void OnDisable()
    {
        PlayerStats.Hurt -= OnHurt;
        Stop();
    }

    private void OnHurt(PlayerStats player, float damage)
    {
        if (player != stats)
        {
            return;
        }

        Stop();
        if (player.CurrentHealth <= 0f)
        {
            // The fall starts right away.
            return;
        }

        animator.SetTrigger(HurtParameter);
        blinking = StartCoroutine(Blink());
    }

    private void Stop()
    {
        if (blinking != null)
        {
            StopCoroutine(blinking);
            blinking = null;
        }

        SetAlpha(1f);
    }

    private IEnumerator Blink()
    {
        float end = Time.time + stats.DamageCooldown;
        yield return new WaitForSeconds(blinkDelay);

        bool isFaint = false;
        while (Time.time < end && !stats.IsDead)
        {
            isFaint = !isFaint;
            SetAlpha(isFaint ? blinkAlpha : 1f);
            yield return new WaitForSeconds(blinkInterval);
        }

        blinking = null;
        SetAlpha(1f);
    }

    private void SetAlpha(float alpha)
    {
        Color color = picture.color;
        color.a = alpha;
        picture.color = color;
    }
}
