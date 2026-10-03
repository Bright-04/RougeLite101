using UnityEngine;

/// <summary>Follows the player smoothly and shakes on hard hits.</summary>
public class CameraFollow : MonoBehaviour
{
    private const string ShakeSetting = "ScreenShake";
    private const float ShakeTime = 0.18f;

    [SerializeField, Range(0.01f, 1f)] private float smoothTime = 0.2f;

    private static CameraFollow active;

    private Vector3 followed;
    private Vector3 velocity;
    private bool hasSnapped;
    private float shakeStrength;
    private float shakeLeft;

    /// <summary>The player can turn the shaking off in the options.</summary>
    public static bool IsShakeOn
    {
        get => PlayerPrefs.GetInt(ShakeSetting, 1) == 1;
        set => PlayerPrefs.SetInt(ShakeSetting, value ? 1 : 0);
    }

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

    /// <param name="strength">The largest distance from the middle, in units.</param>
    public static void Shake(float strength)
    {
        if (active == null || !IsShakeOn)
        {
            return;
        }

        // A weak shake must not cut off a strong one.
        if (active.shakeLeft <= 0f || strength >= active.shakeStrength)
        {
            active.shakeStrength = strength;
            active.shakeLeft = ShakeTime;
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
        transform.position = followed + ShakeOffset();
    }

    private Vector3 ShakeOffset()
    {
        if (shakeLeft <= 0f)
        {
            return Vector3.zero;
        }

        shakeLeft -= Time.unscaledDeltaTime;
        return Random.insideUnitCircle * (shakeStrength * Mathf.Clamp01(shakeLeft / ShakeTime));
    }
}
