using UnityEngine;

/// <summary>Shows the player's spells in the order of their keys.</summary>
public class SpellCasterUI : MonoBehaviour
{
    [SerializeField] private SpellSlotUI[] slots;

    private SpellCaster caster;
    private PlayerStats player;

    private void Update()
    {
        if (caster == null)
        {
            caster = FindAnyObjectByType<SpellCaster>();
            if (caster == null)
            {
                return;
            }

            player = caster.GetComponent<PlayerStats>();
        }

        for (int i = 0; i < slots.Length; i++)
        {
            Spell spell = i < caster.spellSlots.Length ? caster.spellSlots[i] : null;
            slots[i].Show(spell, caster.GetCooldownRemaining(i), player.CurrentMana);
        }
    }
}
