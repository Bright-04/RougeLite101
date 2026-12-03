using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Options for how loud the music and the effects are.</summary>
public class SoundOptions : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider effectsSlider;

    private void Awake()
    {
        musicSlider.onValueChanged.AddListener(volume => AudioPlayer.MusicVolume = volume);
        effectsSlider.onValueChanged.AddListener(volume => AudioPlayer.EffectsVolume = volume);

        // Lets the player hear the new volume when the handle is let go.
        EventTrigger.Entry release = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        release.callback.AddListener(_ => AudioPlayer.Play(Sound.Hit));
        effectsSlider.gameObject.AddComponent<EventTrigger>().triggers.Add(release);
    }

    private void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(AudioPlayer.MusicVolume);
        effectsSlider.SetValueWithoutNotify(AudioPlayer.EffectsVolume);
    }
}
