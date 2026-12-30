using UnityEngine;
using UnityEngine.UI;

/// <summary>Makes a button click.</summary>
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => AudioPlayer.Play(Sound.Button));
    }
}
