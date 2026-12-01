using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Which audio file belongs to which moment, and how loud it is.</summary>
[CreateAssetMenu(fileName = "SoundLibrary", menuName = "Audio/Sound Library")]
public class SoundLibrarySO : ScriptableObject
{
    [Serializable]
    public class SoundEntry
    {
        public Sound sound;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Tooltip("0.1 plays it up to 10% higher or lower, so that repeated sounds are not all the same.")]
        [Range(0f, 0.3f)] public float pitchSpread;
        [Tooltip("Is always played, no matter how many other sounds there are.")]
        public bool isImportant;
    }

    [Serializable]
    public class MusicEntry
    {
        public Music music;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    [SerializeField] private SoundEntry[] sounds = Array.Empty<SoundEntry>();
    [SerializeField] private MusicEntry[] music = Array.Empty<MusicEntry>();

    public IReadOnlyList<SoundEntry> Sounds => sounds;
    public IReadOnlyList<MusicEntry> MusicPieces => music;

    public SoundEntry Find(Sound sound)
    {
        return sounds.FirstOrDefault(entry => entry.sound == sound);
    }

    public MusicEntry Find(Music piece)
    {
        return music.FirstOrDefault(entry => entry.music == piece);
    }
}
