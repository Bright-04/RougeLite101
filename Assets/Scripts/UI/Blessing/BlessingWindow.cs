using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows what a blessing gives and takes before the player accepts it.</summary>
public class BlessingWindow : MonoBehaviour
{
    [SerializeField] private UiWindow window;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text effectsText;
    [SerializeField] private Button acceptButton;
    [SerializeField] private Button leaveButton;

    private Action onAccepted;

    private void Awake()
    {
        acceptButton.onClick.AddListener(Accept);
        leaveButton.onClick.AddListener(window.Close);
    }

    public void Offer(BuffSO blessing, Action accepted)
    {
        onAccepted = accepted;
        titleText.text = $"Blessing of {blessing.buffName}";
        effectsText.text = PlayerStatModifierSO.DescribeAll(blessing.modifiersData);
        window.Open();
    }

    private void Accept()
    {
        window.Close();
        onAccepted?.Invoke();
    }
}
