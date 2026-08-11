using UnityEngine;

[CreateAssetMenu(menuName = "Dungeon/Theme")]
public class ThemeSO : ScriptableObject
{
    /// <summary>A group of enemies that can wait in a fight room.</summary>
    [System.Serializable]
    public class EnemyGroup
    {
        public RoomSpawnProfileSO enemies;
        [Tooltip("First floor of the theme on which the group appears. 1 is the theme's first floor.")]
        [Min(1)] public int firstFloor = 1;
        [Tooltip("How many rooms away from the start the group appears at the earliest.")]
        [Min(1)] public int firstDepth = 1;
    }

    public string themeName = "Forest";

    [Header("Floors")]
    public FloorArtSO art;
    [Tooltip("Number of fights on the theme's first floor, second floor and so on.")]
    public int[] fightsPerFloor = { 3, 4, 4, 5 };

    [Header("Fights")]
    public EnemyGroup[] enemyGroups;
    public RoomSpawnProfileSO[] bosses;

    [Header("Room Contents")]
    [Tooltip("One of these stands in the treasure room.")]
    public GameObject[] treasures;
    [Tooltip("One of these stands in the blessing room.")]
    public GameObject[] blessings;
    public GameObject exit;

    [Header("Fixed Rooms")]
    public GameObject spawnRoomPrefab;
    public GameObject exitRoomPrefab;

    [Header("Enemy Rooms")]
    public GameObject[] enemyRoomPrefabs;

    [Header("Special Rooms")]
    public GameObject[] specialRoomPrefabs;

    [Header("Buff Rooms")]
    public GameObject[] buffRoomPrefabs;

    [Header("Boss Rooms")]
    public GameObject[] bossRoomPrefabs;

    [Header("Optional map color")]
    public Color mapColor = Color.green;

    [Header("Connections")]
    public GameObject corridorPrefab;

    [Header("Spawn packs used by rooms of this theme")]
    public SpawnPackSO[] spawnPacks;
}