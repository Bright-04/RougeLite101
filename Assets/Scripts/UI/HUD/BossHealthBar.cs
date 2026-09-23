using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The boss's name and health at the top of the screen. Hidden while there is no boss.</summary>
public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private GameObject content;
    [SerializeField] private Image healthBar;
    [SerializeField] private TMP_Text nameText;

    public static BossHealthBar Instance { get; private set; }

    private void Awake()
    {
        // The HUD of a newly loaded scene is removed again, so it must not take over from the one that stays.
        if (Instance == null)
        {
            Instance = this;
        }

        Hide();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void Show(string bossName)
    {
        nameText.text = bossName;
        healthBar.fillAmount = 1f;
        content.SetActive(true);
    }

    public void SetHealth(float current, float max)
    {
        healthBar.fillAmount = Mathf.Clamp01(current / max);
    }

    public void Hide()
    {
        content.SetActive(false);
    }
}
