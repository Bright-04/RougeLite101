using TMPro;
using UnityEngine;

/// <summary>A text that names a key, or the button of the gamepad while that is in use.</summary>
[RequireComponent(typeof(TMP_Text))]
public class KeyHint : MonoBehaviour
{
    [SerializeField] private string keyboard;
    [SerializeField] private string gamepad;

    private void OnEnable()
    {
        ActiveInput.Changed += Show;
        Show();
    }

    private void OnDisable()
    {
        ActiveInput.Changed -= Show;
    }

    private void Show()
    {
        GetComponent<TMP_Text>().text = ActiveInput.IsGamepad ? gamepad : keyboard;
    }
}
