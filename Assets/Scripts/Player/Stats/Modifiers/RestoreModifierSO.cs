using UnityEngine;

/// <summary>Gives back health or mana.</summary>
[CreateAssetMenu(fileName = "NewRestore", menuName = "StatModifier/Restore")]
public class RestoreModifierSO : PlayerStatModifierSO
{
    private enum Resource
    {
        Health,
        Mana
    }

    [SerializeField] private Resource resource;

    public override void Apply(PlayerStats player, float amount)
    {
        if (resource == Resource.Health)
        {
            player.RestoreHealth(amount);
        }
        else
        {
            player.RestoreMana(amount);
        }
    }

    public override string Describe(float amount)
    {
        return $"Restores {amount:0} {(resource == Resource.Health ? "health" : "mana")}";
    }
}
