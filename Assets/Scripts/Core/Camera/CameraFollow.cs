using UnityEngine;

/// <summary>Follows the player smoothly, shakes on hard hits and jumps a little on hits and shots.</summary>
public class CameraFollow : MonoBehaviour
{
    private const string ShakeSetting = "ScreenShake";
    private const float ShortestShake = 0.12f;
    private const float ShakeTimePerUnit = 0.8f;
    private const float ShakeSpeed = 28f;
    private const float MaxKick = 0.4f;

    [SerializeField, Range(0.01f, 1f)] private float smoothTime = 0.2f;

    private static CameraFollow active;

    private Vector3 followed;
    private Vector3 velocity;
    private bool hasSnapped;
    private float shakeStrength;
    private float shakeTime;
    private float shakeLeft;
    private Spring kickX = new Spring(4f, 0.6f);
    private Spring kickY = new Spring(4f, 0.6f);

    /// <summary>The player can turn every shaking and jumping of the camera off in the options.</summary>
    public static bool IsShakeOn
    {
        get => PlayerPrefs.GetInt(ShakeSetting, 1) == 1;
        set => PlayerPrefs.SetInt(ShakeSetting, value ? 1 : 0);
    }

    private static bool CanMove => active != null && IsShakeOn;

    private void OnEnable()
    {
        active = this;
    }

    private void OnDisable()
    {
        if (active == this)
        {
            active = null;
        }
    }

    /// <summary>Strong shakes also last longer.</summary>
    /// <param name="strength">The largest distance from the middle, in units.</param>
    public static void Shake(float strength)
    {
        // A weak shake must not cut off a strong one.
        if (CanMove && strength > 0f && strength >= active.CurrentShake)
        {
            active.shakeStrength = strength;
            active.shakeTime = ShortestShake + strength * ShakeTimePerUnit;
            active.shakeLeft = active.shakeTime;
        }
    }

    /// <summary>Pushes the camera in a direction, from where it swings back.</summary>
    public static void Kick(Vector2 offset)
    {
        if (CanMove)
        {
            active.kickX.Punch(offset.x);
            active.kickY.Punch(offset.y);
        }
    }

    // Strongest at the start, then quickly calmer.
    private float CurrentShake
    {
        get
        {
            float left = shakeTime > 0f ? Mathf.Clamp01(shakeLeft / shakeTime) : 0f;
            return shakeStrength * left * left;
        }
    }

    private void LateUpdate()
    {
        PlayerMovement player = PlayerMovement.Instance;
        if (player == null)
        {
            return;
        }

        Vector3 target = new Vector3(player.transform.position.x, player.transform.position.y, transform.position.z);
        followed = hasSnapped ? Vector3.SmoothDamp(followed, target, ref velocity, smoothTime) : target;
        hasSnapped = true;
        transform.position = followed + ShakeOffset() + KickOffset();
    }

    // Uses real time, because the shaking has to go on while a hit stops the game.
    private Vector3 ShakeOffset()
    {
        if (shakeLeft <= 0f)
        {
            return Vector3.zero;
        }

        shakeLeft -= Time.unscaledDeltaTime;

        // Smooth noise looks like a push. Random jumps between frames look like a fault.
        float time = Time.unscaledTime * ShakeSpeed;
        var direction = new Vector2(Mathf.PerlinNoise(time, 0f), Mathf.PerlinNoise(0f, time)) * 2f - Vector2.one;
        return Vector2.ClampMagnitude(direction * 2f, 1f) * CurrentShake;
    }

    private Vector3 KickOffset()
    {
        kickX.Step(Time.unscaledDeltaTime);
        kickY.Step(Time.unscaledDeltaTime);
        return Vector2.ClampMagnitude(new Vector2(kickX.Value, kickY.Value), MaxKick);
    }
}
