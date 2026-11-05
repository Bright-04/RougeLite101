using System.Collections;
using UnityEngine;

/// <summary>Shows the player's fall and opens the lose screen after it.</summary>
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(Animator))]
public class PlayerDeath : MonoBehaviour
{
    private static readonly int DeadParameter = Animator.StringToHash("Dead");

    [Tooltip("Seconds from the last hit to the lose screen.")]
    [SerializeField] private float duration = 1.8f;
    [SerializeField] private WeaponHolder weaponHolder;

    private PlayerStats stats;
    private Animator animator;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        animator = GetComponent<Animator>();
        stats.Died += OnDied;
        stats.Revived += OnRevived;
    }

    private void OnDestroy()
    {
        stats.Died -= OnDied;
        stats.Revived -= OnRevived;
    }

    private void OnDied()
    {
        // The next scene turns the controls on again.
        if (InputManager.Instance != null)
        {
            InputManager.Instance.StopGameplay();
        }

        weaponHolder.gameObject.SetActive(false);
        animator.SetBool(DeadParameter, true);
        StartCoroutine(EndRun());
    }

    private void OnRevived()
    {
        weaponHolder.gameObject.SetActive(true);
        animator.SetBool(DeadParameter, false);
    }

    private IEnumerator EndRun()
    {
        yield return new WaitForSeconds(duration);

        RunResultController results = RunResultController.Instance;
        if (results == null || !results.ShowLose(stats))
        {
            Debug.LogError("PlayerDeath: The lose screen could not be shown, so the player returns to the hub.", this);
            HubReturn.Go();
        }
    }
}
