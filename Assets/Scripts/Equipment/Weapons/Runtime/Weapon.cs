using UnityEngine;

/// <summary>A weapon in the player's hand. It decides when and how it attacks; the holder moves its picture.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public abstract class Weapon : MonoBehaviour
{
    private float readyAt;

    public WeaponDefinitionSO Definition { get; private set; }
    public SpriteRenderer Picture { get; private set; }

    /// <summary>Degrees the tip is raised above the aim right now.</summary>
    public virtual float Raise => Definition.Hold.RestAngle;

    /// <summary>How far the weapon is pushed forward right now.</summary>
    public virtual float Push => 0f;

    /// <summary>The direction of an attack that has begun. Moving the mouse no longer turns it.</summary>
    public virtual Vector2? LockedAim => null;

    protected WeaponHolder Holder { get; private set; }

    public void Init(WeaponDefinitionSO definition, WeaponHolder holder)
    {
        Definition = definition;
        Holder = holder;
        Picture = GetComponent<SpriteRenderer>();
        Picture.sprite = definition.ItemImage;
    }

    public void Use()
    {
        if (Time.time < readyAt)
        {
            return;
        }

        readyAt = Time.time + Definition.Cooldown;
        AudioPlayer.Play(Definition.Hold.AttackSound);
        Attack();
    }

    protected abstract void Attack();

    protected HitDamage RollDamage()
    {
        return PlayerDamage.Weapon(Definition, GetComponentInParent<PlayerStats>());
    }
}
