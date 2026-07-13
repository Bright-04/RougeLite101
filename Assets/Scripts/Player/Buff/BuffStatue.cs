using UnityEngine;

/// <summary>Gives its blessing to the player once.</summary>
public class BuffStatue : MonoBehaviour, IInteractable
{
    [SerializeField] private BuffSO buff;

    private bool used;

    public void Interact(GameObject interactor)
    {
        if (used || buff == null)
        {
            return;
        }

        PlayerStatModifierSO.ApplyAll(buff.modifiersData, interactor);
        used = true;
    }

    public string GetInteractionText(GameObject interactor)
    {
        return used || buff == null ? "" : $"[F] Receive {buff.buffName} Blessing";
    }
}
