using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>One spell slot of the HUD with its remaining cooldown.</summary>
public class SpellSlotUI : MonoBehaviour
{
    private static readonly Color Ready = Color.white;
    private static readonly Color NotEnoughMana = new Color(1f, 1f, 1f, 0.35f);

    [SerializeField] private Image icon;
    [SerializeField] private Image cooldownShade;
    [SerializeField] private TMP_Text cooldownText;

    /// <param name="spell">Null shows an empty slot.</param>
    public void Show(Spell spell, float cooldownRemaining, float mana)
    {
        icon.enabled = spell != null;
        bool isCoolingDown = spell != null && cooldownRemaining > 0f;
        cooldownShade.enabled = isCoolingDown;
        cooldownText.enabled = isCoolingDown;
        if (spell == null)
        {
            return;
        }

        icon.sprite = spell.icon;
        icon.color = mana >= spell.manaCost ? Ready : NotEnoughMana;
        if (isCoolingDown)
        {
            cooldownShade.fillAmount = cooldownRemaining / spell.cooldown;
            cooldownText.SetText("{0}", Mathf.CeilToInt(cooldownRemaining));
        }
    }
}
