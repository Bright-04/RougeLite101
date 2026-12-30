using System.Collections;
using UnityEngine;

/// <summary>One attack of a RangedEnemyAI, which plays the animation and waits for the wind-up and cooldown.</summary>
public abstract class EnemyAttack : MonoBehaviour, IEnemyBehaviour
{
    [Tooltip("Seconds from the start of the attack animation until the attack happens.")]
    [SerializeField, Min(0f)] private float windUp = 1f;
    [Tooltip("Seconds until the enemy moves again after the attack.")]
    [SerializeField, Min(0f)] private float cooldown = 5f;

    /// <summary>False for attacks that come from above.</summary>
    public virtual bool NeedsClearLine => true;

    public float WindUp => windUp;
    public float Cooldown => cooldown;

    public abstract IEnumerator Perform(Transform target);

    /// <summary>Where a shot starts: at the muzzle, or in front of a wall that the muzzle reaches into.</summary>
    protected Vector2 GetShotStart(Transform muzzle)
    {
        return Walls.LastFreePoint(GetComponent<EnemyMover>().Center, muzzle.position);
    }
}
