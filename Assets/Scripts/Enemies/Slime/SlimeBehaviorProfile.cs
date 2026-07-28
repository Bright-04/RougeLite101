using System;
using UnityEngine;

/// <summary>Tuning values of one slime type. Each slime prefab has its own.</summary>
[Serializable]
public class SlimeBehaviorProfile
{
    [Header("Awareness")]
    public float detectionRange = 6f;
    [Tooltip("The slime gives up when the player is further away than this.")]
    public float loseInterestRange = 9f;
    [Tooltip("Walls hide the player and block attacks.")]
    public bool requireLineOfSight = true;
    public float reactionDelayMin = 0.35f;
    public float reactionDelayMax = 0.8f;

    [Header("Movement")]
    public float chaseSpeedMultiplier = 1f;
    public float wanderSpeedMultiplier = 0.62f;
    public float wanderRadius = 2.5f;
    public float idleDurationMin = 1f;
    public float idleDurationMax = 3f;
    public float wanderDurationMin = 1.5f;
    public float wanderDurationMax = 4f;

    [Header("Attack")]
    [Tooltip("Attacks when the gap between the slime's and the player's body is smaller than this.")]
    public float attackRange = 0.25f;
    [Tooltip("A started attack stops when the gap gets larger than this.")]
    public float attackExitRange = 0.6f;
    public float attackDamage = 10f;
    public float attackKnockbackForce = 10f;
    public float attackHitRadius = 0.7f;
    [Tooltip("Center of the hit area, from the body's center. Y is in front of the slime, X is to its side.")]
    public Vector2 attackHitOffset = new Vector2(0f, 0.45f);
    public float attackWindupDuration = 0.35f;
    public float attackCommitDuration = 0.2f;
    public float recoverDuration = 0.65f;
    public float attackCooldown = 1.2f;
    public float hurtDuration = 0.3f;

    [Header("Close to the player")]
    [Tooltip("Speed while closing the last bit of distance.")]
    [Range(0.45f, 0.65f)] public float meleeHoldSpeedMultiplier = 0.55f;
    [Tooltip("Extra distance the player must gain before the slime runs again.")]
    public float meleeHoldExitBuffer = 0.25f;

    [Header("Advanced")]
    public float minThinkInterval = 0.35f;
    public float maxThinkInterval = 0.7f;
    public float pathRefreshIntervalMin = 0.25f;
    public float pathRefreshIntervalMax = 0.45f;
    public float facingLockDuration = 0.22f;
    public int walkablePointAttempts = 8;
    public float spawnSnapRadius = 1.5f;
    public float targetSnapRadius = 1.2f;

    /// <summary>Corrects values that contradict each other.</summary>
    public void Validate()
    {
        detectionRange = Mathf.Max(0.1f, detectionRange);
        loseInterestRange = Mathf.Max(detectionRange + 0.5f, loseInterestRange);
        reactionDelayMax = Mathf.Max(reactionDelayMin, reactionDelayMax);
        idleDurationMax = Mathf.Max(idleDurationMin, idleDurationMax);
        wanderDurationMax = Mathf.Max(wanderDurationMin, wanderDurationMax);
        attackRange = Mathf.Max(0.05f, attackRange);
        attackExitRange = Mathf.Max(attackRange + 0.1f, attackExitRange);
        attackHitRadius = Mathf.Max(0.05f, attackHitRadius);
        minThinkInterval = Mathf.Max(0.05f, minThinkInterval);
        maxThinkInterval = Mathf.Max(minThinkInterval, maxThinkInterval);
        pathRefreshIntervalMax = Mathf.Max(pathRefreshIntervalMin, pathRefreshIntervalMax);
        walkablePointAttempts = Mathf.Max(1, walkablePointAttempts);
        spawnSnapRadius = Mathf.Max(0.1f, spawnSnapRadius);
        targetSnapRadius = Mathf.Max(0.1f, targetSnapRadius);
    }
}
