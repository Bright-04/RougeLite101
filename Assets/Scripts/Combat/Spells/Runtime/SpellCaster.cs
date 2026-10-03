using UnityEngine;
using UnityEngine.InputSystem;

public class SpellCaster : MonoBehaviour
{
    public Spell[] spellSlots; // drag your 3 spells here in inspector

    private PlayerStats stats;
    private Animator animator;
    private PlayerControls playerControls;
    private float[] cooldownTimers;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        animator = GetComponent<Animator>();
        cooldownTimers = new float[spellSlots.Length];      

    }

    private void Start()
    {
        // Đợi đến Start để đảm bảo InputManager đã Awake
        if (InputManager.Instance == null)
        {
            Debug.LogError("InputManager.Instance is null! Make sure InputManager prefab exists in the scene.");
            return;
        }
        
        playerControls = InputManager.Instance.Controls;
        playerControls.Combat.SpellCasting.performed += OnSpellCastingPerformed;
        
    }

    private void OnDestroy()
    {
        if (playerControls != null)
            playerControls.Combat.SpellCasting.performed -= OnSpellCastingPerformed;
    }

    private void Update()
    {
        for (int i = 0; i < cooldownTimers.Length; i++)
        {
            if (cooldownTimers[i] > 0)
                cooldownTimers[i] -= Time.deltaTime;
        }
    }

    /// <returns>Seconds until the spell can be cast again.</returns>
    public float GetCooldownRemaining(int index)
    {
        if (index >= 0 && index < cooldownTimers.Length)
            return Mathf.Max(0, cooldownTimers[index]);
        return 0;
    }

    private void OnSpellCastingPerformed(InputAction.CallbackContext context)
    {
        // Kiểm tra xem UI có đang active không
        if (InputManager.Instance != null && InputManager.Instance.IsUIActive())
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            TryCastSpell(0);
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
            TryCastSpell(1);
        else if (Keyboard.current.digit3Key.wasPressedThisFrame)
            TryCastSpell(2);
    }


    private void TryCastSpell(int index)
    {
        if (index >= spellSlots.Length) return;

        Spell spell = spellSlots[index];
        if (spell == null)
        {
            return;
        }

        if (cooldownTimers[index] > 0)
        {
            return;
        }

        if (stats.CurrentMana < spell.manaCost)
        {
            return;
        }

        CastSpell(spell);
        stats.UseMana(spell.manaCost);
        cooldownTimers[index] = spell.cooldown;
    }


    private void CastSpell(Spell spell)
    {
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (!string.IsNullOrEmpty(spell.castAnimation))
            animator.SetTrigger(spell.castAnimation);

        if (spell.spellPrefab == null)
        {
            return;
        }

        HitDamage damage = PlayerDamage.Spell(spell.damage, stats.Sheet);
        Vector2 handPosition = (Vector2)transform.position + Vector2.up * 0.5f;
        bool isThrown = spell.spellPrefab.GetComponent<PlayerProjectile>() != null;
        GameObject effect = Instantiate(spell.spellPrefab, isThrown ? handPosition : mouseWorldPos, Quaternion.identity);

        if (effect.TryGetComponent(out PlayerProjectile projectile))
        {
            projectile.Launch(mouseWorldPos - handPosition, damage);
        }
        else if (effect.TryGetComponent(out LightningSpell lightning))
        {
            lightning.Strike(damage);
        }
    }
}
