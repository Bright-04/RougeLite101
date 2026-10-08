using System.Collections.Generic;
using UnityEngine;

/// <summary>Leaves fading pictures of the player behind during a dash.</summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(SpriteRenderer))]
public class DashTrail : MonoBehaviour
{
    [SerializeField] private float interval = 0.04f;
    [SerializeField] private float fadeTime = 0.3f;
    [SerializeField] private Color color = new Color(1f, 1f, 1f, 0.4f);

    private readonly List<SpriteRenderer> ghosts = new List<SpriteRenderer>();

    private PlayerMovement movement;
    private SpriteRenderer picture;
    private float nextGhostTime;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        picture = GetComponent<SpriteRenderer>();
    }

    private void OnDestroy()
    {
        foreach (SpriteRenderer ghost in ghosts)
        {
            if (ghost != null)
            {
                Destroy(ghost.gameObject);
            }
        }
    }

    private void LateUpdate()
    {
        // The ghosts belong to the scene, so a scene change takes them away.
        ghosts.RemoveAll(ghost => ghost == null);

        foreach (SpriteRenderer ghost in ghosts)
        {
            Color faded = ghost.color;
            faded.a = Mathf.MoveTowards(faded.a, 0f, color.a / fadeTime * Time.deltaTime);
            ghost.color = faded;
            ghost.enabled = faded.a > 0f;
        }

        if (movement.IsDashing && Time.time >= nextGhostTime)
        {
            nextGhostTime = Time.time + interval;
            LeaveGhost();
        }
    }

    private void LeaveGhost()
    {
        SpriteRenderer ghost = ghosts.Find(other => !other.enabled);
        if (ghost == null)
        {
            ghost = new GameObject("Dash Ghost").AddComponent<SpriteRenderer>();
            ghosts.Add(ghost);
        }

        ghost.transform.position = transform.position;
        ghost.transform.localScale = transform.lossyScale;
        ghost.sharedMaterial = picture.sharedMaterial;
        ghost.sprite = picture.sprite;
        ghost.flipX = picture.flipX;
        ghost.sortingLayerID = picture.sortingLayerID;
        ghost.sortingOrder = picture.sortingOrder - 1;
        ghost.color = color;
        ghost.enabled = true;
    }
}
