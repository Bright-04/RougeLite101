using System;

/// <summary>What the AI Director chose after a room.</summary>
public sealed class DdaDecision
{
    public DateTime Time { get; }
    public DdaProfileType Previous { get; }
    public DdaProfileType Chosen { get; }
    public string Reason { get; }

    public DdaDecision(DateTime time, DdaProfileType previous, DdaProfileType chosen, string reason)
    {
        Time = time;
        Previous = previous;
        Chosen = chosen;
        Reason = reason;
    }
}
