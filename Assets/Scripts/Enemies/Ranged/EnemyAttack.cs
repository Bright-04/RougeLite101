using System.Collections;
using UnityEngine;

/// <summary>One attack of a RangedEnemyAI, which plays the animation and waits for the wind-up and cooldown.</summary>
public abstract class EnemyAttack : MonoBehaviour, IEnemyBehaviour
{
    [Tooltip("Seconds from the start of the attack animation until the attack happens.")]
    [SerializeField, Min(0f)] private float windUp = 1f;
    [Tooltip("Seconds until the enemy moves again after the attack.")]
    [SerializeField, Min(0f)] private float cooldown = 5f;

    public float WindUp => windUp;
    public float Cooldown => cooldown;

    public abstract IEnumerator Perform(Transform target);
}
