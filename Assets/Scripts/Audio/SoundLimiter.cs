using System.Collections.Generic;

/// <summary>Stops the same sound from starting many times at once, for example when a spell hits a whole room.</summary>
public sealed class SoundLimiter
{
    private const float MinGap = 0.05f;

    private readonly Dictionary<Sound, float> lastStarts = new Dictionary<Sound, float>();

    /// <returns>False if the sound has only just started.</returns>
    public bool TryStart(Sound sound, float now)
    {
        if (lastStarts.TryGetValue(sound, out float last) && now - last < MinGap)
        {
            return false;
        }

        lastStarts[sound] = now;
        return true;
    }
}
