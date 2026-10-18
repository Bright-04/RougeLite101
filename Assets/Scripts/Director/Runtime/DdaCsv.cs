using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Writes the history of the adaptive difficulty as tables. Numbers look the same on every computer.</summary>
public static class DdaCsv
{
    public static IEnumerable<string> Decisions(IEnumerable<DdaDecision> decisions)
    {
        return decisions
            .Select(decision => FormattableString.Invariant(
                $"\"{decision.Time:HH:mm:ss}\",\"{decision.Previous}\",\"{decision.Chosen}\",\"{decision.Reason}\""))
            .Prepend("Timestamp,PreviousDifficulty,NewDifficulty,TriggerReason");
    }

    public static IEnumerable<string> Graph(IEnumerable<DdaGraphPoint> points)
    {
        return points
            .Select(point => FormattableString.Invariant($"{point.Time:F2},{point.Score:F2},{point.Difficulty:F2}"))
            .Prepend("TimestampSinceStartup,PerformanceScore,DifficultyLevel");
    }
}
