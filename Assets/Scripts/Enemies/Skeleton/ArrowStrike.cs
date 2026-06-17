using UnityEngine;

public class ArrowStrike : MonoBehaviour
{
    [SerializeField] private float damage = 10f;

    private bool hasDamaged;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasDamaged)
            return;

        PlayerStats player = other.GetComponent<PlayerStats>();

        if (player != null)
        {
            float multiplier = DdaTelemetryService.Instance != null ? DdaTelemetryService.Instance.currentModifiers.DamageMultiplier : 1f;
            float actualDamage = Mathf.Max(damage, 25f) * multiplier;
            player.TakeDamage(actualDamage);
            hasDamaged = true;
            
        }


    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}