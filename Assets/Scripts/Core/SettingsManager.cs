using System;
using System.Diagnostics;
using UnityEngine;

namespace DumbassBenkyou
{
    [DefaultExecutionOrder(-900)]
    public sealed class SettingsManager : MonoBehaviour
    {
        public static SettingsManager Instance { get; private set; }
        public event Action Changed;
        public AppSettingsData Data => SaveManager.Instance.Data.settings;

        private void Awake() => Instance = this;

        public void ApplyAll()
        {
            AudioListener.volume = Data.masterVolume;
            QualitySettings.vSyncCount = Data.vsync ? 1 : 0;
            QualitySettings.SetQualityLevel(Mathf.Clamp(Data.quality, 0, QualitySettings.names.Length - 1), true);
            ResolutionManager.Instance.ApplySaved();
            Changed?.Invoke();
        }

        public void SetMaster(float value) { Data.masterVolume = value; AudioListener.volume = value; Persist(); }
        public void SetMusic(float value) { Data.musicVolume = value; AudioManager.Instance?.ApplyVolumes(); Persist(); }
        public void SetAmbience(float value) { Data.ambienceVolume = value; AudioManager.Instance?.ApplyVolumes(); Persist(); }
        public void SetUi(float value) { Data.uiVolume = value; Persist(); }
        public void SetVsync(bool value) { Data.vsync = value; QualitySettings.vSyncCount = value ? 1 : 0; Persist(); }
        public void SetQuality(int value) { Data.quality = value; QualitySettings.SetQualityLevel(value, true); Persist(); }
        public void SetStartMinimized(bool value) { Data.startMinimized = value; Persist(); }

        public void OpenDataFolder()
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", Application.persistentDataPath) { UseShellExecute = true }); }
            catch (Exception exception) { UnityEngine.Debug.LogWarning(exception.Message); }
        }

        private void Persist() { SaveManager.Instance.Save(); Changed?.Invoke(); }
    }
}

