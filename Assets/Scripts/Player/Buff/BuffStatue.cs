using UnityEngine;

/// <summary>Offers its blessing to the player once. The player may leave it.</summary>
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

        FindAnyObjectByType<BlessingWindow>().Offer(buff, () => Give(interactor));
    }

    public string GetInteractionText(GameObject interactor)
    {
        return used || buff == null ? "" : $"{ActiveInput.InteractKey} Blessing of {buff.buffName}";
    }

    private void Give(GameObject receiver)
    {
        PlayerStatModifierSO.ApplyAll(buff.modifiersData, receiver);
        used = true;
        AudioPlayer.Play(Sound.Blessing);
    }
}
