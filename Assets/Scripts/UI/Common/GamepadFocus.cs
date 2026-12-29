using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Lets a gamepad walk through menus: one button always has the focus and a frame around it.
/// It is created at the start and lives until the game closes. Mouse and keyboard are not affected.
/// </summary>
public class GamepadFocus : MonoBehaviour
{
    private const string PrefabName = "GamepadFocus";

    private static readonly Vector3[] Corners = new Vector3[4];

    private static Selectable screenButton;
    private static GameObject returnTarget;

    [SerializeField] private RectTransform frame;
    [Tooltip("How far the frame stands out, in units of its canvas.")]
    [SerializeField] private float frameMargin = 6f;

    // Buttons behind the open window, with the navigation they had before.
    private readonly Dictionary<Selectable, Navigation> blocked = new Dictionary<Selectable, Navigation>();

    private Canvas canvas;
    private UiWindow lastWindow;
    private Object focusedMenu;
    private Vector2 lastPosition;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        screenButton = null;
        returnTarget = null;
        DontDestroyOnLoad(Instantiate(Resources.Load<GamepadFocus>(PrefabName)).gameObject);
    }

    /// <summary>For scenes that are a menu themselves: the button to start with, until the scene ends.</summary>
    public static void UseScreen(Selectable firstButton)
    {
        screenButton = firstButton;
    }

    /// <summary>Goes from an item to a button that does something with it. ReturnToItem leads back.</summary>
    public static void GoToAction(GameObject item, params Selectable[] actions)
    {
        Selectable action = actions.FirstOrDefault(CanFocus);
        if (action != null)
        {
            returnTarget = item;
            EventSystem.current.SetSelectedGameObject(action.gameObject);
        }
    }

    /// <summary>Goes to the first button of a page that has just been opened. Does nothing for a page without one.</summary>
    public static void GoInto(GameObject page)
    {
        Selectable first = page.GetComponentsInChildren<Selectable>().FirstOrDefault(CanFocus);
        if (ActiveInput.IsGamepad && first != null)
        {
            EventSystem.current.SetSelectedGameObject(first.gameObject);
        }
    }

    /// <returns>False if the focus did not come from an item.</returns>
    public static bool ReturnToItem()
    {
        if (returnTarget == null || !returnTarget.activeInHierarchy)
        {
            return false;
        }

        EventSystem.current.SetSelectedGameObject(returnTarget);
        returnTarget = null;
        return true;
    }

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        frame.gameObject.SetActive(false);
        ActiveInput.Changed += ShowOrHideMouse;
    }

    private void OnDestroy()
    {
        ActiveInput.Changed -= ShowOrHideMouse;
    }

    // After the menus have opened, closed or hidden buttons in this frame.
    private void LateUpdate()
    {
        UiWindow window = UiWindow.Top;
        if (window != lastWindow)
        {
            lastWindow = window;
            KeepFocusInside(window);
        }

        EventSystem events = EventSystem.current;
        if (!ActiveInput.IsGamepad || events == null)
        {
            focusedMenu = null;
            frame.gameObject.SetActive(false);
            return;
        }

        Object menu = window != null ? window : (Object)screenButton;
        if (menu != focusedMenu)
        {
            focusedMenu = menu;
            returnTarget = null;
            events.SetSelectedGameObject(null);
            if (menu != null)
            {
                Focus(events, window != null ? First(window) : screenButton);
            }
        }

        // Without a menu the player walks around, and the same buttons fight.
        if (menu == null)
        {
            events.SetSelectedGameObject(null);
            frame.gameObject.SetActive(false);
            return;
        }

        GameObject focused = events.currentSelectedGameObject;
        if (focused == null || !focused.TryGetComponent(out Selectable current) || !CanFocus(current))
        {
            if (!ReturnToItem())
            {
                Focus(events, Nearest(Choices(window)));
            }
        }
        else if (focused.GetComponent<ItemSlotUI>() != null)
        {
            returnTarget = null;
        }

        ShowFrame(events.currentSelectedGameObject);
    }

    private static void Focus(EventSystem events, Selectable target)
    {
        if (target != null)
        {
            events.SetSelectedGameObject(target.gameObject);
        }
    }

    // Items come first. The way out comes last, because the gamepad has its own button for it.
    private static Selectable First(UiWindow window)
    {
        return Choices(window)
            .OrderBy(choice => choice == window.CloseButton)
            .ThenByDescending(choice => choice.TryGetComponent(out ItemSlotUI slot) && slot.Item != null)
            .FirstOrDefault();
    }

    private void KeepFocusInside(UiWindow window)
    {
        foreach (KeyValuePair<Selectable, Navigation> entry in blocked)
        {
            if (entry.Key != null)
            {
                entry.Key.navigation = entry.Value;
            }
        }

        blocked.Clear();
        if (window == null)
        {
            return;
        }

        foreach (Selectable selectable in Selectable.allSelectablesArray)
        {
            if (!selectable.transform.IsChildOf(window.transform))
            {
                blocked[selectable] = selectable.navigation;
                selectable.navigation = new Navigation { mode = Navigation.Mode.None };
            }
        }
    }

    private static IEnumerable<Selectable> Choices(UiWindow window)
    {
        IEnumerable<Selectable> all = window != null ? window.GetComponentsInChildren<Selectable>() : Selectable.allSelectablesArray;
        return all.Where(CanFocus);
    }

    private Selectable Nearest(IEnumerable<Selectable> choices)
    {
        return choices.OrderBy(choice => ((Vector2)choice.transform.position - lastPosition).sqrMagnitude).FirstOrDefault();
    }

    private static bool CanFocus(Selectable target)
    {
        return target != null && target.isActiveAndEnabled && target.IsInteractable();
    }

    private void ShowFrame(GameObject target)
    {
        frame.gameObject.SetActive(target != null);
        if (target == null)
        {
            return;
        }

        // The canvases lie on the screen, so world positions are pixels.
        ((RectTransform)target.transform).GetWorldCorners(Corners);
        frame.position = (Corners[0] + Corners[2]) / 2f;
        frame.sizeDelta = (Vector2)(Corners[2] - Corners[0]) / canvas.scaleFactor + Vector2.one * (2f * frameMargin);
        lastPosition = target.transform.position;
    }

    private static void ShowOrHideMouse()
    {
        Cursor.visible = !ActiveInput.IsGamepad;
    }
}
