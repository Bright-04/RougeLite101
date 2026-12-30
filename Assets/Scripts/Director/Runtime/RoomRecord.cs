/// <summary>What happened in the fight of one room.</summary>
public sealed class RoomRecord
{
    public string RoomName { get; set; }
    public bool IsBossRoom { get; set; }
    public float Seconds { get; set; }
    public float PlayerHealth { get; set; }
    public float PlayerMaxHealth { get; set; }
    public float DamageTaken { get; set; }
    public int HitsTaken { get; set; }
    public int Kills { get; set; }
}
