using System.Collections;
using UnityEngine;

/// <summary>Marks the ground under the target, waits so the player can leave, then drops arrows there.</summary>
public class ArrowRainAttack : EnemyAttack
{
    [SerializeField] private GameObject warningPrefab;
    [SerializeField] private EnemyHitbox arrowsPrefab;
    [Tooltip("Where the mark goes, measured from the target.")]
    [SerializeField] private Vector2 offset = new Vector2(0f, -1.5f);
    [Tooltip("Seconds between the mark and the arrows.")]
    [SerializeField, Min(0f)] private float dodgeTime = 0.5f;

    private GameObject warning;

    public override bool NeedsClearLine => false;

    public override IEnumerator Perform(Transform target)
    {
        Vector3 position = target.position + (Vector3)offset;
        warning = Instantiate(warningPrefab, position, Quaternion.identity);

        yield return new WaitForSeconds(dodgeTime);

        Destroy(warning);
        Instantiate(arrowsPrefab, position, Quaternion.identity);
    }

    // Killing the archer cancels the attack, so its mark must go too.
    private void OnDisable()
    {
        if (warning != null)
        {
            Destroy(warning);
        }
    }
}
