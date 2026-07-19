using UnityEngine;

/// <summary>Rates how well the player did in a room, from 0 (struggling) to 100 (perfect).</summary>
[System.Serializable]
public sealed class DdaScoreCalculator
{
    [Header("Weights (add up to 1)")]
    [SerializeField] private float hpWeight = 0.35f;
    [SerializeField] private float damageTakenWeight = 0.40f;
    [SerializeField] private float hitsTakenWeight = 0.20f;
    [SerializeField] private float clearTimeWeight = 0.04f;
    [SerializeField] private float killWeight = 0.01f;

    [Header("Seconds for the best and worst clear time rating")]
    [SerializeField] private float normalRoomFastClearSeconds = 20f;
    [SerializeField] private float normalRoomSlowClearSeconds = 75f;
    [SerializeField] private float bossRoomFastClearSeconds = 45f;
    [SerializeField] private float bossRoomSlowClearSeconds = 150f;

    [Header("Hits taken for the worst rating")]
    [SerializeField] private float normalRoomMaxHits = 6f;
    [SerializeField] private float bossRoomMaxHits = 10f;

    [Header("Kills for the best rating")]
    [SerializeField] private float normalRoomExpectedKills = 4f;
    [SerializeField] private float bossRoomExpectedKills = 1f;

    public float Calculate(DdaTelemetryService.RoomTelemetrySample sample)
    {
        bool isBoss = sample.isBossRoom;
        float maxHp = Mathf.Max(1f, sample.playerMaxHp);

        float hpScore = Mathf.Clamp01(sample.playerHpEnd / maxHp);
        float damageScore = 1f - Mathf.Clamp01(sample.damageTaken / maxHp);
        float hitsScore = 1f - Mathf.Clamp01(sample.hitsTaken / (isBoss ? bossRoomMaxHits : normalRoomMaxHits));
        float killScore = Mathf.Clamp01(sample.enemiesKilled / (isBoss ? bossRoomExpectedKills : normalRoomExpectedKills));
        float clearTimeScore = isBoss
            ? Mathf.InverseLerp(bossRoomSlowClearSeconds, bossRoomFastClearSeconds, sample.clearTime)
            : Mathf.InverseLerp(normalRoomSlowClearSeconds, normalRoomFastClearSeconds, sample.clearTime);

        return 100f * Mathf.Clamp01(
            hpScore * hpWeight +
            damageScore * damageTakenWeight +
            hitsScore * hitsTakenWeight +
            clearTimeScore * clearTimeWeight +
            killScore * killWeight);
    }
}
