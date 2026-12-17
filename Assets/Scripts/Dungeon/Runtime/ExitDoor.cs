using UnityEngine;

/// <summary>The portal at the end of a floor. It leads to the next floor, or ends the run on the last one.</summary>
[RequireComponent(typeof(Collider2D))]
public class ExitDoor : MonoBehaviour
{
    private DungeonManager manager;
    private bool isUsed;

    private void Awake()
    {
        Collider2D trigger = GetComponent<Collider2D>();
        trigger.isTrigger = true;
        trigger.enabled = true;
    }

    public void Init(DungeonManager owner)
    {
        manager = owner;
        isUsed = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        RunResultController result = RunResultController.Instance;
        if (isUsed || result.IsRunFinished || !other.CompareTag("Player"))
        {
            return;
        }

        isUsed = true;
        if (!RunResultRules.ShouldCompleteRunFromExitPortal(manager.currentFloor, manager.maxFloor))
        {
            manager.LoadNextFloor();
        }
        else if (!result.TryCompleteRunFromExitPortal())
        {
            isUsed = false;
        }
    }
}
