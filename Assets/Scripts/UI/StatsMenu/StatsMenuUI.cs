using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the player's stats while the stats window is open.</summary>
public class StatsMenuUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text experienceText;
    [SerializeField] private Image experienceBar;
    [Tooltip("One name per line.")]
    [SerializeField] private TMP_Text names;
    [Tooltip("One value per line, in the same order as the names.")]
    [SerializeField] private TMP_Text values;

    private void OnEnable()
    {
        PlayerStats player = FindAnyObjectByType<PlayerStats>();
        if (player != null)
        {
            Show(player.Sheet);
        }
    }

    // The game stands still while the window is open, so nothing changes until it is opened again.
    private void Show(StatSheet sheet)
    {
        levelText.text = $"Level {sheet.Level}";
        experienceText.text = $"{sheet.Experience:F0}/{sheet.ExperienceToNextLevel:F0}";
        experienceBar.fillAmount = sheet.Experience / sheet.ExperienceToNextLevel;

        names.text = string.Join("\n", "Health", "Mana", "Mana per second", "Attack damage", "Ability power",
            "Defense", "Crit chance", "Crit damage", "Luck");
        values.text = string.Join("\n",
            $"{sheet.Get(StatType.MaxHealth):F0}",
            $"{sheet.Get(StatType.MaxMana):F0}",
            $"{sheet.Get(StatType.ManaRegen):F1}",
            $"{sheet.Get(StatType.AttackDamage):F0}",
            $"{sheet.Get(StatType.AbilityPower):F0}",
            $"{sheet.Get(StatType.Defense):F0}",
            $"{sheet.Get(StatType.CritChance) * 100f:F0}%",
            $"{sheet.Get(StatType.CritDamage) * 100f:F0}%",
            $"{sheet.Get(StatType.Luck):F0}");
    }
}
