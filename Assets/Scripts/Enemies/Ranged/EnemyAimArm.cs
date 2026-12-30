using UnityEngine;

/// <summary>Turns a weapon arm towards the player while its owner attacks.</summary>
public class EnemyAimArm : MonoBehaviour
{
    [Tooltip("Added to the aim angle, for arms that are not drawn pointing right.")]
    [SerializeField] private float angleOffset;

    private RangedEnemyAI owner;

    private void Awake()
    {
        owner = GetComponentInParent<RangedEnemyAI>();
    }

    private void Update()
    {
        if (!owner.IsAttacking || owner.Target == null)
        {
            transform.localRotation = Quaternion.identity;
            return;
        }

        Vector2 direction = owner.Target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + angleOffset);
    }
}
