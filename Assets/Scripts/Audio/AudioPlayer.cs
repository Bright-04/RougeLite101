using System.Linq;
using UnityEngine;

/// <summary>Plays all sounds and the music. It is created at the start and lives until the game closes.</summary>
public class AudioPlayer : MonoBehaviour
{
    private const string PrefabName = "AudioPlayer";
    private const string EffectsSetting = "EffectsVolume";
    private const string MusicSetting = "MusicVolume";
    private const float NormalEffectsVolume = 0.8f;
    private const float NormalMusicVolume = 0.5f;
    private const int VoiceCount = 16;
    private const float FadeSeconds = 1.5f;

    private static AudioPlayer instance;

    [SerializeField] private SoundLibrarySO library;

    private readonly SoundLimiter limiter = new SoundLimiter();

    // The first one is kept free for important sounds.
    private AudioSource[] voices;
    private AudioSource currentMusic;
    private AudioSource fadingMusic;
    private float currentMusicVolume;
    private float currentFade;
    private float fadingFrom;

    public SoundLibrarySO Library => library;

    public static Music PlayingMusic { get; private set; }

    /// <summary>From 0 to 1. The game remembers it.</summary>
    public static float EffectsVolume
    {
        get => PlayerPrefs.GetFloat(EffectsSetting, NormalEffectsVolume);
        set => PlayerPrefs.SetFloat(EffectsSetting, Mathf.Clamp01(value));
    }

    /// <summary>From 0 to 1. The game remembers it.</summary>
    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(MusicSetting, NormalMusicVolume);
        set => PlayerPrefs.SetFloat(MusicSetting, Mathf.Clamp01(value));
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        PlayingMusic = Music.None;
        instance = Instantiate(Resources.Load<AudioPlayer>(PrefabName));
        DontDestroyOnLoad(instance.gameObject);
    }

    public static void Play(Sound sound)
    {
        if (instance != null && sound != Sound.None)
        {
            instance.PlayEffect(sound);
        }
    }

    /// <summary>Changes softly to another piece. The piece that is already playing goes on.</summary>
    public static void PlayMusic(Music music)
    {
        if (instance != null && music != PlayingMusic)
        {
            PlayingMusic = music;
            instance.ChangeMusic(music);
        }
    }

    private void Awake()
    {
        voices = Enumerable.Range(0, VoiceCount).Select(_ => AddSource(false)).ToArray();
        currentMusic = AddSource(true);
        fadingMusic = AddSource(true);
    }

    // Unscaled time: the music also changes while a window pauses the game.
    private void Update()
    {
        currentFade = Mathf.MoveTowards(currentFade, 1f, Time.unscaledDeltaTime / FadeSeconds);
        currentMusic.volume = currentFade * currentMusicVolume * MusicVolume;
        fadingMusic.volume = (1f - currentFade) * fadingFrom;
        if (currentFade >= 1f && fadingMusic.isPlaying)
        {
            fadingMusic.Stop();
        }
    }

    private AudioSource AddSource(bool isMusic)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = isMusic;
        return source;
    }

    private void PlayEffect(Sound sound)
    {
        SoundLibrarySO.SoundEntry entry = library.Find(sound);
        if (entry == null || (!limiter.TryStart(sound, Time.unscaledTime) && !entry.isImportant))
        {
            return;
        }

        AudioSource voice = voices.Skip(1).FirstOrDefault(source => !source.isPlaying);
        if (voice == null)
        {
            if (!entry.isImportant)
            {
                return;
            }

            voice = voices[0];
        }

        voice.clip = entry.clip;
        voice.volume = entry.volume * EffectsVolume;
        voice.pitch = 1f + Random.Range(-entry.pitchSpread, entry.pitchSpread);
        voice.Play();
    }

    private void ChangeMusic(Music music)
    {
        (currentMusic, fadingMusic) = (fadingMusic, currentMusic);
        fadingFrom = fadingMusic.volume;
        currentFade = 0f;

        SoundLibrarySO.MusicEntry entry = library.Find(music);
        currentMusic.Stop();
        currentMusic.volume = 0f;
        currentMusicVolume = entry != null ? entry.volume : 0f;
        currentMusic.clip = entry?.clip;
        if (currentMusic.clip != null)
        {
            currentMusic.Play();
        }
    }
}
