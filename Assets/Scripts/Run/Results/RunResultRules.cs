using UnityEngine;
using RougeLite.Run;

// Pure decision rules only.
// No Unity object orchestration, scene loading, UI toggles, coroutine control, or save/load side effects belongs here.
public static class RunResultRules
{
    public static bool CanShowLose(bool isRunFinished)
    {
        return !isRunFinished;
    }

    public static bool CanShowWin(bool isRunFinished, PlayerStats playerStats)
    {
        return !isRunFinished && playerStats != null && !playerStats.IsDead;
    }

    public static bool ShouldCompleteRunFromExitPortal(int currentFloor, int maxFloor)
    {
        return currentFloor >= maxFloor;
    }

    public static string BuildSummaryText(RunResultType resultType, int stars, PlayerStats playerStats, int floor)
    {
        if (resultType == RunResultType.Lose)
        {
            return floor > 0 ? $"Reached floor {floor}" : "Try again from the hub.";
        }

        if (playerStats == null)
        {
            return $"Stars Earned: {stars}";
        }

        int currentHp = Mathf.Max(0, Mathf.RoundToInt(playerStats.CurrentHealth));
        int maxHp = Mathf.Max(1, Mathf.RoundToInt(playerStats.MaxHealth));

        return $"HP Remaining: {currentHp}/{maxHp}";
    }
}
