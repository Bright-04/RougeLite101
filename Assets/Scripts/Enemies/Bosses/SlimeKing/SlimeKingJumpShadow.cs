using UnityEngine;

/// <summary>Follows the player and shows where the king will land. Always a place where the king's body fits.</summary>
public class SlimeKingJumpShadow : MonoBehaviour
{
    private Transform target;   // player
    private Vector2 bodyCenter;
    private float bodyRadius;
    private bool isLocked = false;

    [SerializeField] private Vector3 offset = new Vector3(0f, -0.2f, 0f); // small offset under feet

    public void Init(Transform player, GameObject king)
    {
        target = player;
        (bodyCenter, bodyRadius) = SpawnRules.BodyOf(king);
    }

    /// <summary>Stop following the player (e.g. right before boss lands).</summary>
    public void LockPosition()
    {
        isLocked = true;
    }

    private void Update()
    {
        if (isLocked || target == null) return;

        Vector2 landing = (Vector2)(target.position + offset) + bodyCenter;
        transform.position = FloorNavigation.NearestFreePlace(landing, bodyRadius) - bodyCenter;
    }
}
