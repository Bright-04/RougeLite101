using UnityEngine;
using UnityEngine.UI;

/// <summary>Buttons of which each one shows its own page. The first page is shown when the group appears.</summary>
public class TabGroup : MonoBehaviour
{
    [SerializeField] private Button[] tabs;
    [Tooltip("One page per tab, in the same order.")]
    [SerializeField] private GameObject[] pages;

    private void Awake()
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;
            tabs[i].onClick.AddListener(() =>
            {
                Show(index);
                GamepadFocus.GoInto(pages[index]);
            });
        }
    }

    private void OnEnable()
    {
        Show(0);
    }

    private void Show(int index)
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            // The tab of the open page cannot be pressed, which also gives it its own look.
            tabs[i].interactable = i != index;
            pages[i].SetActive(i == index);
        }
    }
}
