using UnityEngine;

/// <summary>What a spell does in the world. The SpellCaster creates it at the feet of the player.</summary>
public interface ISpellEffect
{
    /// <param name="aim">The place in the world the player points at.</param>
    void Cast(Vector2 aim, HitDamage damage);
}
