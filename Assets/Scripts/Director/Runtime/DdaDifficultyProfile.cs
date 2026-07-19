public enum DdaProfileType
{
    Assist,
    Balanced,
    Challenge
}

/// <summary>One of the three difficulty levels the AI Director switches between, and why it was chosen.</summary>
public sealed class DdaDifficultyProfile
{
    public DdaProfileType Type { get; }
    public string Reason { get; }
    public DdaRuntimeModifiers Modifiers { get; }

    private DdaDifficultyProfile(DdaProfileType type, string reason, DdaRuntimeModifiers modifiers)
    {
        Type = type;
        Reason = reason;
        Modifiers = modifiers;
    }

    public static DdaDifficultyProfile Assist(string reason)
    {
        return new DdaDifficultyProfile(DdaProfileType.Assist, reason,
            new DdaRuntimeModifiers(spawn: 0.5f, health: 0.5f, damage: 0.5f, speed: 0.6f));
    }

    public static DdaDifficultyProfile Balanced(string reason)
    {
        return new DdaDifficultyProfile(DdaProfileType.Balanced, reason, new DdaRuntimeModifiers());
    }

    public static DdaDifficultyProfile Challenge(string reason)
    {
        return new DdaDifficultyProfile(DdaProfileType.Challenge, reason,
            new DdaRuntimeModifiers(spawn: 1.5f, health: 1.5f, damage: 1.5f, speed: 1.5f));
    }
}
