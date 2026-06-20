using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace DumbassBenkyou
{
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        public event Action Changed;
        public string CurrentTrackName => musicClips.Count == 0 ? "No music files found" : musicClips[currentTrack].name;
        public bool IsPlaying => musicSource != null && musicSource.isPlaying;
        private AudioSource musicSource;
        private AudioSource uiSource;
        private readonly Dictionary<string, AudioSource> ambienceSources = new Dictionary<string, AudioSource>();
        private readonly List<AudioClip> musicClips = new List<AudioClip>();
        private int currentTrack;
        private bool initialized;

        private void Awake() => Instance = this;

        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            uiSource = gameObject.AddComponent<AudioSource>();
            foreach (var name in new[] { "Rain", "Cafe", "Fireplace", "Keyboard", "Wind" })
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.loop = true;
                source.clip = AudioClip.Create($"{name} silent placeholder", 4410, 1, 44100, false);
                ambienceSources[name] = source;
            }
            ApplyVolumes();
            StartCoroutine(LoadAudioLibrary());
        }

        public void ToggleMusic()
        {
            if (musicClips.Count == 0) { NotificationManager.Instance.Show("Music folder is empty", "Add .wav, .ogg, or .mp3 files in StreamingAssets/Music."); return; }
            if (musicSource.isPlaying) musicSource.Pause(); else musicSource.Play();
            Changed?.Invoke();
        }

        public void Next() => SelectTrack(1);
        public void Previous() => SelectTrack(-1);

        private void SelectTrack(int direction)
        {
            if (musicClips.Count == 0) return;
            var wasPlaying = musicSource.isPlaying;
            if (SaveManager.Instance.Data.settings.shuffleMusic && musicClips.Count > 1)
            {
                var next = currentTrack;
                while (next == currentTrack) next = UnityEngine.Random.Range(0, musicClips.Count);
                currentTrack = next;
            }
            else currentTrack = (currentTrack + direction + musicClips.Count) % musicClips.Count;
            musicSource.clip = musicClips[currentTrack];
            if (wasPlaying) musicSource.Play();
            Changed?.Invoke();
        }

        public void SetLoop(bool value) { SaveManager.Instance.Data.settings.loopMusic = value; musicSource.loop = value; SaveManager.Instance.Save(); Changed?.Invoke(); }
        public void SetShuffle(bool value) { SaveManager.Instance.Data.settings.shuffleMusic = value; SaveManager.Instance.Save(); Changed?.Invoke(); }

        public void SetAmbientVolume(string name, float value)
        {
            var data = SaveManager.Instance.Data.settings;
            switch (name)
            {
                case "Rain": data.rainVolume = value; break;
                case "Cafe": data.cafeVolume = value; break;
                case "Fireplace": data.fireplaceVolume = value; break;
                case "Keyboard": data.keyboardVolume = value; break;
                case "Wind": data.windVolume = value; break;
            }
            ApplyVolumes(); SaveManager.Instance.Save(); Changed?.Invoke();
        }

        public float GetAmbientVolume(string name)
        {
            var data = SaveManager.Instance.Data.settings;
            return name switch { "Rain" => data.rainVolume, "Cafe" => data.cafeVolume, "Fireplace" => data.fireplaceVolume, "Keyboard" => data.keyboardVolume, _ => data.windVolume };
        }

        public void ApplyVolumes()
        {
            if (!initialized) return;
            var data = SaveManager.Instance.Data.settings;
            musicSource.volume = data.musicVolume;
            musicSource.loop = data.loopMusic;
            uiSource.volume = data.uiVolume;
            foreach (var pair in ambienceSources)
            {
                pair.Value.volume = GetAmbientVolume(pair.Key) * data.ambienceVolume;
                if (pair.Value.volume > 0.001f && !pair.Value.isPlaying) pair.Value.Play();
                else if (pair.Value.volume <= 0.001f && pair.Value.isPlaying) pair.Value.Pause();
            }
        }

        public void PlayCompletion()
        {
            if (uiSource == null) return;
            uiSource.PlayOneShot(CreateChime(), SaveManager.Instance.Data.settings.uiVolume);
        }

        private IEnumerator LoadAudioLibrary()
        {
            var musicDirectory = Path.Combine(Application.streamingAssetsPath, "Music");
            var ambienceDirectory = Path.Combine(Application.streamingAssetsPath, "Ambience");
            Directory.CreateDirectory(musicDirectory);
            Directory.CreateDirectory(ambienceDirectory);
            foreach (var path in Directory.GetFiles(musicDirectory).Where(IsSupported).OrderBy(path => path))
            {
                yield return LoadClip(path, clip => musicClips.Add(clip));
            }
            if (musicClips.Count > 0) musicSource.clip = musicClips[0];
            foreach (var pair in ambienceSources)
            {
                var path = Directory.GetFiles(ambienceDirectory).FirstOrDefault(file => IsSupported(file) && Path.GetFileNameWithoutExtension(file).IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) >= 0);
                if (!string.IsNullOrEmpty(path)) yield return LoadClip(path, clip => pair.Value.clip = clip);
            }
            ApplyVolumes(); Changed?.Invoke();
        }

        private static IEnumerator LoadClip(string path, Action<AudioClip> completed)
        {
            using var request = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri, GetAudioType(path));
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success) { Debug.LogWarning($"Audio skipped: {path} ({request.error})"); yield break; }
            var clip = DownloadHandlerAudioClip.GetContent(request);
            clip.name = Path.GetFileNameWithoutExtension(path);
            completed(clip);
        }

        private static bool IsSupported(string path)
        {
            var extension = Path.GetExtension(path).ToLowerInvariant();
            return extension == ".wav" || extension == ".ogg" || extension == ".mp3";
        }

        private static AudioType GetAudioType(string path) => Path.GetExtension(path).ToLowerInvariant() switch { ".ogg" => AudioType.OGGVORBIS, ".mp3" => AudioType.MPEG, _ => AudioType.WAV };

        private static AudioClip CreateChime()
        {
            const int rate = 44100;
            var samples = new float[rate];
            for (var i = 0; i < samples.Length; i++)
            {
                var t = i / (float)rate;
                samples[i] = Mathf.Sin(2f * Mathf.PI * 523.25f * t) * Mathf.Exp(-4.5f * t) * 0.18f
                           + Mathf.Sin(2f * Mathf.PI * 659.25f * t) * Mathf.Exp(-5.5f * t) * 0.10f;
            }
            var clip = AudioClip.Create("Original completion chime", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}

