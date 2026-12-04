using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Casts the player's spells with the keys 1, 2 and 3.</summary>
public class SpellCaster : MonoBehaviour
{
    [Tooltip("In the order of their keys.")]
    [SerializeField] private Spell[] spellSlots;

    private PlayerStats stats;
    private PlayerControls controls;
    private float[] readyAt;

    public IReadOnlyList<Spell> Spells => spellSlots;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        readyAt = new float[spellSlots.Length];
    }

    private void Start()
    {
        if (InputManager.Instance == null)
        {
            Debug.LogError("InputManager.Instance is null! Make sure InputManager prefab exists in the scene.");
            return;
        }

        controls = InputManager.Instance.Controls;
        controls.Combat.SpellCasting.performed += OnSpellCastingPerformed;
    }

    private void OnDestroy()
    {
        if (controls != null)
        {
            controls.Combat.SpellCasting.performed -= OnSpellCastingPerformed;
        }
    }

    /// <returns>Seconds until the spell can be cast again.</returns>
    public float GetCooldownRemaining(int slot)
    {
        return Mathf.Max(0f, readyAt[slot] - Time.time);
    }

    private void OnSpellCastingPerformed(InputAction.CallbackContext context)
    {
        if (InputManager.Instance.IsUIActive())
        {
            return;
        }

        Vector2 aim = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        for (int slot = 0; slot < spellSlots.Length; slot++)
        {
            if (Keyboard.current[Key.Digit1 + slot].wasPressedThisFrame)
            {
                TryCast(slot, aim);
                return;
            }
        }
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
