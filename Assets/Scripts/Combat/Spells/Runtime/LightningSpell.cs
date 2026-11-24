using UnityEngine;

/// <summary>A lightning strike where the player points.</summary>
public class LightningSpell : MonoBehaviour, ISpellEffect
{
    [SerializeField] private float lifetime = 0.5f;
    [SerializeField] private float radius = 1f;

    public void Cast(Vector2 aim, HitDamage damage)
    {
        transform.position = aim;
        SpellArea.Strike(aim, radius, damage);
        Destroy(gameObject, lifetime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
