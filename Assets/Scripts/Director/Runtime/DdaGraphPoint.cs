/// <summary>The rating of the player and the difficulty at one moment, both from 0 to 100.</summary>
public readonly struct DdaGraphPoint
{
    public readonly float Time;
    public readonly float Score;
    public readonly float Difficulty;

    public DdaGraphPoint(float time, float score, float difficulty)
    {
        Time = time;
        Score = score;
        Difficulty = difficulty;
    }
}
