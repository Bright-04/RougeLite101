using UnityEngine;

/// <summary>Fireflies or embers around the camera. The particle system holds everything that all themes share.</summary>
[RequireComponent(typeof(ParticleSystem))]
public class FloatingSpecks : MonoBehaviour
{
    public void Set(FloorArtSO.Air air)
    {
        ParticleSystem specks = GetComponent<ParticleSystem>();
        specks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = specks.main;
        main.startColor = air.color;
        ParticleSystem.EmissionModule emission = specks.emission;
        emission.rateOverTime = air.perSecond;
        ParticleSystem.VelocityOverLifetimeModule velocity = specks.velocityOverLifetime;
        velocity.x = air.drift.x;
        velocity.y = air.drift.y;

        specks.Play();
    }
}
