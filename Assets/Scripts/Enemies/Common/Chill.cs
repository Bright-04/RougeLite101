using System.Linq;
using UnityEngine;

/// <summary>Slows an enemy for a while and shows ice at its feet. Ends with the enemy's death.</summary>
public class Chill : MonoBehaviour, IEnemyBehaviour
{
    private EnemyMover mover;
    private GameObject ice;
    private float timeLeft;

    /// <summary>Slows the enemy. If it is slowed already, the time starts again.</summary>
    /// <param name="slowdown">0.5 is half speed.</param>
    public static void Apply(EnemyMover mover, float slowdown, float seconds, Sprite icePicture)
    {
        if (!mover.TryGetComponent(out Chill chill))
        {
            chill = mover.gameObject.AddComponent<Chill>();
            chill.mover = mover;
            chill.ice = CreateIce(mover, icePicture);
        }

        mover.Slowdown = slowdown;
        chill.timeLeft = seconds;
    }

    private static GameObject CreateIce(EnemyMover mover, Sprite picture)
    {
        GameObject ice = new GameObject("Ice");
        ice.transform.position = GroundBelow(mover);
        // Some enemies are scaled. Keeping the world scale keeps the ice at the normal pixel size.
        ice.transform.SetParent(mover.transform, true);

        SpriteRenderer renderer = ice.AddComponent<SpriteRenderer>();
        renderer.sprite = picture;
        renderer.sortingOrder = 1;
        return ice;
    }

    private static Vector2 GroundBelow(EnemyMover mover)
    {
        // Flying enemies have their shadow far below the body.
        SpriteRenderer shadow = mover.GetComponentsInChildren<SpriteRenderer>().FirstOrDefault(part => part.name == "Shadow");
        if (shadow != null)
        {
            return shadow.bounds.center;
        }

        (Vector2 center, float radius) = SpawnRules.BodyOf(mover.gameObject);
        return (Vector2)mover.transform.position + center + Vector2.down * radius;
    }

    private void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            Destroy(this);
        }
    }

    private void OnDisable()
    {
        mover.Slowdown = 1f;
        Destroy(ice);
    }
}
