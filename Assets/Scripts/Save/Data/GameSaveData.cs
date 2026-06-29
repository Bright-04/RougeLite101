using System;
using System.Collections.Generic;

/// <summary>
/// Everything one save file holds.
/// JsonUtility cannot store null objects, so the "has" flags say which parts are real.
/// </summary>
[Serializable]
public class GameSaveData
{
    public const int CurrentVersion = 2;

    public int version = CurrentVersion;

    public bool hasPlayer;
    public PlayerStatsData stats;
    public PlayerMoneySaveData money;
    public SafeInventorySaveData safeInventory;
    public DungeonInventorySaveData dungeonInventory;
    public EquipmentSaveData equipment;

    public bool hasHubPosition;
    public GameHomePositionData hubPosition;

    public List<ShopSaveData> shops = new List<ShopSaveData>();
}
