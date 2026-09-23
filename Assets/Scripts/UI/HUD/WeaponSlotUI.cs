using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>One weapon slot of the HUD. A right click asks to take the weapon off.</summary>
public class WeaponSlotUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image icon;
    [Tooltip("The bright frame around the weapon in use.")]
    [SerializeField] private GameObject activeFrame;

    public event Action OnRightClick;

    public void Show(WeaponDefinitionSO weapon, bool isActive)
    {
        icon.enabled = weapon != null;
        icon.sprite = weapon != null ? weapon.ItemImage : null;
        activeFrame.SetActive(isActive && weapon != null);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick?.Invoke();
        }
    }
}
