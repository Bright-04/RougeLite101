using UnityEngine;

/// <summary>Builds a player with known stats for tests.</summary>
public static class TestPlayer
{
    public static PlayerStats AddTo(GameObject target)
    {
        // The difficulty of an earlier test or play session would change the damage.
        AIDirector.StartRun();

        PlayerStats stats = target.AddComponent<PlayerStats>();
        TestItems.SetPrivate(stats, "sheet", CreateSheet());
        stats.RefillHealthAndMana();
        return stats;
    }

    public static StatSheet CreateSheet()
    {
        StatValues start = new StatValues
        {
            [StatType.MaxHealth] = 100f,
            [StatType.MaxMana] = 100f,
            [StatType.AttackDamage] = 4f,
            [StatType.AbilityPower] = 5f,
            [StatType.CritChance] = 0.1f,
            [StatType.CritDamage] = 1.5f,
            [StatType.MoveSpeed] = 10f
        };
        StatValues growth = new StatValues { [StatType.MaxHealth] = 10f, [StatType.AttackDamage] = 2f };
        return new StatSheet(start, growth);
    }
}
