using System;

/// <summary>Saved player progress. The stats themselves follow from the level, so they are not saved.</summary>
[Serializable]
public class PlayerStatsData
{
    // Stays negative when a save file has no player stats in it.
    public float level = -1f;
    public float currentExp;

    public PlayerStatsData()
    {
    }

    public PlayerStatsData(PlayerStats stats)
    {
        level = stats.Sheet.Level;
        currentExp = stats.Sheet.Experience;
    }
}
