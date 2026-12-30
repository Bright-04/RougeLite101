using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Health, mana and experience of the player.</summary>
public class PlayerStatusUI : MonoBehaviour
{
    [SerializeField] private Image healthBar;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image manaBar;
    [SerializeField] private Image experienceBar;

    private PlayerStats player;

    private void Update()
    {
        if (player == null)
        {
            player = FindAnyObjectByType<PlayerStats>();
            if (player == null)
            {
                return;
            }
        }

        healthBar.fillAmount = player.CurrentHealth / player.MaxHealth;
        healthText.SetText("{0}/{1}", Mathf.CeilToInt(player.CurrentHealth), Mathf.CeilToInt(player.MaxHealth));
        manaBar.fillAmount = player.CurrentMana / player.MaxMana;
        experienceBar.fillAmount = player.Sheet.Experience / player.Sheet.ExperienceToNextLevel;
    }
}
