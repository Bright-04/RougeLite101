using UnityEngine;
using UnityEngine.UI;

/// <summary>One weapon slot of the HUD.</summary>
public class WeaponSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [Tooltip("The bright frame around the weapon in use.")]
    [SerializeField] private GameObject activeFrame;

    public void Show(WeaponDefinitionSO weapon, bool isActive)
    {
        icon.enabled = weapon != null;
        icon.sprite = weapon != null ? weapon.ItemImage : null;
        activeFrame.SetActive(isActive && weapon != null);
    }
}
