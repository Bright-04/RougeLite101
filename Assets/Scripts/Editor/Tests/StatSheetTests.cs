using NUnit.Framework;

public class StatSheetTests
{
    private StatSheet sheet;

    [SetUp]
    public void SetUp()
    {
        StatValues start = new StatValues
        {
            [StatType.MaxHealth] = 100f,
            [StatType.AttackDamage] = 4f,
            [StatType.CritChance] = 0.1f,
            [StatType.CritDamage] = 1.5f
        };
        StatValues growth = new StatValues { [StatType.MaxHealth] = 10f, [StatType.AttackDamage] = 2f };
        sheet = new StatSheet(start, growth);
    }

    [TestCase(0f, 0.1f)]
    [TestCase(0.2f, 0.3f)]
    [TestCase(20f, 1f)]
    [TestCase(-0.1f, 0f)]
    [TestCase(-5f, 0f)]
    public void CritChance_StaysBetweenZeroAndOne(float bonus, float expected)
    {
        sheet.AddBonus(StatType.CritChance, bonus);
        Assert.AreEqual(expected, sheet.Get(StatType.CritChance), 0.0001f);
    }

    [TestCase(0.5f, 2f)]
    [TestCase(-9f, 1f)]
    public void CritDamage_NeverWeakensAHit(float bonus, float expected)
    {
        sheet.AddBonus(StatType.CritDamage, bonus);
        Assert.AreEqual(expected, sheet.Get(StatType.CritDamage), 0.0001f);
    }

    [Test]
    public void RemovingArmor_KeepsTheBlessing()
    {
        sheet.AddBonus(StatType.MaxHealth, -150f);
        sheet.AddBonus(StatType.MaxHealth, 30f);
        sheet.AddBonus(StatType.MaxHealth, -30f);
        sheet.AddBonus(StatType.MaxHealth, 150f);
        Assert.AreEqual(100f, sheet.Get(StatType.MaxHealth), 0.0001f);
    }

    [Test]
    public void ClearBonuses_KeepsLevels()
    {
        sheet.GainExperience(10f);
        sheet.AddBonus(StatType.AttackDamage, 20f);
        sheet.ClearBonuses();
        Assert.AreEqual(6f, sheet.Get(StatType.AttackDamage));
    }

    [Test]
    public void OneKill_CanGiveSeveralLevels()
    {
        // Levels cost 10, then 15, then 22 experience.
        Assert.AreEqual(2, sheet.GainExperience(30f));
        Assert.AreEqual(2, sheet.Level);
        Assert.AreEqual(5f, sheet.Experience);
        Assert.AreEqual(22f, sheet.ExperienceToNextLevel);
        Assert.AreEqual(120f, sheet.Get(StatType.MaxHealth));
        Assert.AreEqual(8f, sheet.Get(StatType.AttackDamage));
    }

    [Test]
    public void SetProgress_GivesTheSameStatsAsPlaying()
    {
        sheet.SetProgress(2, 5f);
        Assert.AreEqual(120f, sheet.Get(StatType.MaxHealth));
        Assert.AreEqual(5f, sheet.Experience);
    }
}
