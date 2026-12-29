using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>One slot with an item in it, for the bag, the worn equipment and the shop.</summary>
public class ItemSlotUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler,
    ISelectHandler, ISubmitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text amountText;
    [SerializeField] private GameObject selectedFrame;
    [Tooltip("Optional. Shows what belongs into the slot while it is empty.")]
    [SerializeField] private GameObject emptyHint;

    public event Action<ItemSlotUI> Clicked;
    public event Action<ItemSlotUI> RightClicked;
    /// <summary>The gamepad wants to do something with the item.</summary>
    public event Action<ItemSlotUI> Submitted;
    public event Action<ItemSlotUI, Vector2> Dragged;
    public event Action<ItemSlotUI> DragEnded;
    public event Action<ItemSlotUI, ItemSlotUI> Dropped;

    public ItemSO Item { get; private set; }

    /// <param name="amount">Shown in the corner. An empty text hides it.</param>
    public void Show(ItemSO item, string amount = "")
    {
        Item = item;
        icon.enabled = item != null;
        icon.sprite = item != null ? item.ItemImage : null;
        amountText.text = item != null ? amount : "";
        if (emptyHint != null)
        {
            emptyHint.SetActive(item == null);
        }
    }

    public void SetSelected(bool isSelected)
    {
        selectedFrame.SetActive(isSelected);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            RightClicked?.Invoke(this);
        }
        else if (!eventData.dragging)
        {
            Clicked?.Invoke(this);
        }
    }

    // Walking over the slots with the gamepad shows what is in them, like a click.
    public void OnSelect(BaseEventData eventData)
    {
        if (ActiveInput.IsGamepad)
        {
            Clicked?.Invoke(this);
        }
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (Item != null)
        {
            Submitted?.Invoke(this);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Drag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Drag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragEnded?.Invoke(this);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null && eventData.pointerDrag.TryGetComponent(out ItemSlotUI source) && source.Item != null)
        {
            Dropped?.Invoke(source, this);
        }
    }

    private void Drag(PointerEventData eventData)
    {
        if (Item != null)
        {
            Dragged?.Invoke(this, eventData.position);
        }
    }
}
