using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Lets the light of a flame grow and shrink a little.</summary>
[RequireComponent(typeof(Light2D))]
public class Flicker : MonoBehaviour
{
    private const float Lowest = 0.85f;
    private const float Highest = 1.1f;
    private const float Speed = 3f;

    private Light2D shine;
    private float steady;
    private float offset;

    private void Start()
    {
        shine = GetComponent<Light2D>();
        steady = shine.intensity;
        offset = Random.value * 100f;
    }

    private void Update()
    {
        shine.intensity = steady * Mathf.Lerp(Lowest, Highest, Mathf.PerlinNoise(offset, Time.time * Speed));
    }
}
