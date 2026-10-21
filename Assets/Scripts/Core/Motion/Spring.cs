using UnityEngine;

/// <summary>
/// A value that swings back to zero, like something on a spring. It moves the same at every frame rate.
/// </summary>
public struct Spring
{
    private readonly float speed;
    private readonly float damping;
    private readonly float swing;
    private float velocity;

    public float Value { get; private set; }

    /// <param name="swingsPerSecond">Higher is stiffer and faster.</param>
    /// <param name="damping">Between 0 and 1. Low values swing for long, high values hardly go past zero.</param>
    public Spring(float swingsPerSecond, float damping)
    {
        this.damping = Mathf.Clamp(damping, 0.05f, 0.95f);
        speed = swingsPerSecond * 2f * Mathf.PI;
        swing = Mathf.Sqrt(1f - this.damping * this.damping);
        velocity = 0f;
        Value = 0f;
    }

    /// <summary>Pushes the spring. From rest it goes out as far as this size, then swings back.</summary>
    public void Punch(float size)
    {
        float shareReached = Mathf.Exp(-damping / swing * Mathf.Atan2(swing, damping));
        velocity += size * speed / shareReached;
    }

    /// <summary>Puts the spring at a distance from rest and lets go.</summary>
    public void Release(float distance)
    {
        Value = distance;
        velocity = 0f;
    }

    public void Stop()
    {
        Release(0f);
    }

    public void Step(float seconds)
    {
        float decay = Mathf.Exp(-damping * speed * seconds);
        float turn = speed * swing;
        float cos = Mathf.Cos(turn * seconds);
        float sin = Mathf.Sin(turn * seconds);

        float value = decay * (Value * cos + (velocity + damping * speed * Value) / turn * sin);
        velocity = decay * (velocity * cos - (speed * speed * Value + damping * speed * velocity) / turn * sin);
        Value = value;
    }
}
