using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Casts the player's spells with the keys 1, 2 and 3, or X, Y and LB.</summary>
public class SpellCaster : MonoBehaviour
{
    [Tooltip("In the order of their keys.")]
    [SerializeField] private Spell[] spellSlots;

    private PlayerStats stats;
    private InputAction[] castActions;
    private float[] readyAt;

    public IReadOnlyList<Spell> Spells => spellSlots;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        readyAt = new float[spellSlots.Length];
    }

    private void Start()
    {
        PlayerControls.CombatActions combat = InputManager.Instance.Controls.Combat;
        castActions = new[] { combat.Spell1, combat.Spell2, combat.Spell3 };
    }

    // The actions are switched off while a window is open and after death.
    private void Update()
    {
        for (int slot = 0; slot < spellSlots.Length; slot++)
        {
            if (castActions[slot].WasPressedThisFrame())
            {
                TryCast(slot, PlayerMovement.Instance.GetSpellTarget());
            }
        }
    }

    /// <returns>Seconds until the spell can be cast again.</returns>
    public float GetCooldownRemaining(int slot)
    {
        return Mathf.Max(0f, readyAt[slot] - Time.time);
    }

    /// <returns>False if the slot is empty, the spell is not ready or there is not enough mana.</returns>
    public bool TryCast(int slot, Vector2 aim)
    {
        Spell spell = spellSlots[slot];
        if (spell == null || GetCooldownRemaining(slot) > 0f || stats.CurrentMana < spell.manaCost)
        {
            return false;
        }

        stats.UseMana(spell.manaCost);
        readyAt[slot] = Time.time + spell.cooldown;
        AudioPlayer.Play(spell.castSound);
        Instantiate(spell.spellPrefab, transform.position, Quaternion.identity)
            .GetComponent<ISpellEffect>()
            .Cast(aim, PlayerDamage.Spell(spell.abilityPowerFactor, stats.Sheet));
        return true;
    }
}
