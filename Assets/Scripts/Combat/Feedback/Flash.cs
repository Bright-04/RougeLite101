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

    private SpriteRenderer picture;
    private Material normalMaterial;
    private Coroutine routine;

    private void Awake()
    {
        picture = BodyPicture.Of(this).Renderer;
        normalMaterial = picture.sharedMaterial;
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
            picture.sharedMaterial = normalMaterial;
        }
    }

    private IEnumerator Run()
    {
        picture.sharedMaterial = flashMaterial;
        yield return new WaitForSeconds(duration);
        Stop();
    }
}
