using System;
using UnityEngine;

namespace DumbassBenkyou
{
    public sealed class ResolutionManager : MonoBehaviour
    {
        public static ResolutionManager Instance { get; private set; }
        public readonly Vector2Int[] Supported = { new Vector2Int(1280, 720), new Vector2Int(1600, 900), new Vector2Int(1920, 1080) };
        public event Action Changed;

        private void Awake() => Instance = this;

        public void ApplySaved()
        {
            var settings = SaveManager.Instance.Data.settings;
            var index = Mathf.Clamp(settings.resolutionIndex, 0, Supported.Length - 1);
            var size = Supported[index];
            Screen.SetResolution(size.x, size.y, settings.fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }

        public void SetResolution(int index)
        {
            var settings = SaveManager.Instance.Data.settings;
            settings.resolutionIndex = Mathf.Clamp(index, 0, Supported.Length - 1);
            ApplySaved(); SaveManager.Instance.Save(); Changed?.Invoke();
        }

        public void ToggleFullscreen()
        {
            var settings = SaveManager.Instance.Data.settings;
            settings.fullscreen = !settings.fullscreen;
            ApplySaved(); SaveManager.Instance.Save(); Changed?.Invoke();
        }
    }
}
