namespace RougeLite.Combat.Damage
{
    /// <summary>Anything the player can hit.</summary>
    public interface IDamageable
    {
        /// <returns>False if the hit did nothing, because the target is dead or cannot be hurt right now.</returns>
        bool TakeDamage(int damage);
    }
}
