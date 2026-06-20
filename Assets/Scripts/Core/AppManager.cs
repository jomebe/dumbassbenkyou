using System;
using System.Collections;
using UnityEngine;

namespace DumbassBenkyou
{
    [DefaultExecutionOrder(500)]
    public sealed class AppManager : MonoBehaviour
    {
        public static AppManager Instance { get; private set; }
        public bool IsReady { get; private set; }

        private void Awake()
        {
            Instance = this;
            Application.runInBackground = true;
            Application.targetFrameRate = 60;
        }

        private IEnumerator Start()
        {
            yield return null;
            SettingsManager.Instance.ApplyAll();
            WindowsWindowController.ApplyStartMinimized();
            ProceduralRoomBuilder.Instance.Build();
            UIManager.Instance.Build();
            TimerManager.Instance.RestoreTimer();
            AudioManager.Instance.Initialize();
            CustomizationManager.Instance.ApplyCurrent();
            DialogueManager.Instance.Say("AppStartup");
            IsReady = true;
        }

        public void RequestQuit()
        {
            if (TimerManager.Instance.IsActive)
            {
                UIManager.Instance.ShowConfirmation("A focus session is active. Quit anyway?", QuitNow);
                return;
            }
            QuitNow();
        }

        public void QuitNow()
        {
            SaveManager.Instance.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
