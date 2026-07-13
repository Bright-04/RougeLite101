using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the player's stats while the stats screen is open.</summary>
public class StatsMenuUI : MonoBehaviour
{
    [Header("Player Reference")]
    public PlayerStats playerStats;

    [Header("UI Text Elements")]
    public TMP_Text levelText;
    public TMP_Text expText;

    [Header("Core Stats")]
    public TMP_Text maxHpText;
    public TMP_Text maxManaText;
    public TMP_Text manaRegenText;

    [Header("Combat Stats")]
    public TMP_Text attackDamageText;
    public TMP_Text abilityPowerText;
    public TMP_Text defenseText;
    public TMP_Text critChanceText;
    public TMP_Text critDamageText;
    public TMP_Text luckText;

    [Header("Progress Bars")]
    public Slider expBar;

    private void Update()
    {
        if (playerStats == null)
        {
            playerStats = FindAnyObjectByType<PlayerStats>();
            if (playerStats == null)
            {
                return;
            }
        }

        ShowProgress(playerStats.Sheet);
        ShowStats(playerStats.Sheet);
    }

    private void ShowProgress(StatSheet sheet)
    {
        SetText(levelText, $"Level: {sheet.Level}");
        SetText(expText, $"EXP: {sheet.Experience:F0} / {sheet.ExperienceToNextLevel:F0}");

        if (expBar != null)
        {
            expBar.maxValue = sheet.ExperienceToNextLevel;
            expBar.value = sheet.Experience;
        }
    }

    private void ShowStats(StatSheet sheet)
    {
        SetText(maxHpText, $"Max HP: {sheet.Get(StatType.MaxHealth):F0}");
        SetText(maxManaText, $"Max Mana: {sheet.Get(StatType.MaxMana):F0}");
        SetText(manaRegenText, $"Mana Regen: {sheet.Get(StatType.ManaRegen):F1}/s");
        SetText(attackDamageText, $"Attack Damage: {sheet.Get(StatType.AttackDamage):F0}");
        SetText(abilityPowerText, $"Ability Power: {sheet.Get(StatType.AbilityPower):F0}");
        SetText(defenseText, $"Defense: {sheet.Get(StatType.Defense):F0}");
        SetText(critChanceText, $"Crit Chance: {sheet.Get(StatType.CritChance) * 100f:F0}%");
        SetText(critDamageText, $"Crit Damage: {sheet.Get(StatType.CritDamage) * 100f:F0}%");
        SetText(luckText, $"Luck: {sheet.Get(StatType.Luck):F0}");
    }

    private static void SetText(TMP_Text label, string text)
    {
        if (label != null)
        {
            label.text = text;
        }
    }
}
