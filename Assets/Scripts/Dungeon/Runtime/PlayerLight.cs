using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>The soft light around the player in the dungeon. The hub has daylight and does not need it.</summary>
[RequireComponent(typeof(Light2D))]
public class PlayerLight : MonoBehaviour
{
    public void Set(FloorArtSO.Lamp lamp)
    {
        Light2D shine = GetComponent<Light2D>();
        shine.color = lamp.color;
        shine.intensity = lamp.intensity;
        shine.pointLightOuterRadius = lamp.radius;
    }

    private void LateUpdate()
    {
        if (PlayerMovement.Instance != null)
        {
            transform.position = PlayerMovement.Instance.transform.position;
        }
    }
}
