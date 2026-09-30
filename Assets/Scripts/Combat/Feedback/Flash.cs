using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>Lets a character light up for a moment when it is hit.</summary>
public class Flash : MonoBehaviour
{
    [FormerlySerializedAs("whiteFlashMat")]
    [SerializeField] private Material flashMaterial;
    [FormerlySerializedAs("restoreDefaultMatTime")]
    [SerializeField] private float duration = 0.1f;
    [Tooltip("Only needed if the picture is on a child.")]
    [SerializeField] private SpriteRenderer targetRenderer;

    private Material normalMaterial;
    private Coroutine routine;

    private void Awake()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<SpriteRenderer>();
        }

        normalMaterial = targetRenderer.sharedMaterial;
    }

    // Disabling ends the coroutine, so the flash has to end here too.
    private void OnDisable()
    {
        Stop();
    }

    public void Play()
    {
        Stop();
        routine = StartCoroutine(Run());
    }

    public void Stop()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
            targetRenderer.sharedMaterial = normalMaterial;
        }
    }

    private IEnumerator Run()
    {
        targetRenderer.sharedMaterial = flashMaterial;
        yield return new WaitForSeconds(duration);
        Stop();
    }
}
