using UnityEngine;
using UnityEngine.SceneManagement;

namespace DumbassBenkyou
{
    public static class RuntimeBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= EnsureAppExists;
            SceneManager.sceneLoaded += EnsureAppExists;
        }

        private static void EnsureAppExists(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Main Room" || Object.FindAnyObjectByType<AppManager>() != null) return;
            var root = new GameObject("dumbassbenkyou App");
            root.AddComponent<SaveManager>();
            root.AddComponent<SettingsManager>();
            root.AddComponent<ResolutionManager>();
            root.AddComponent<ProgressionManager>();
            root.AddComponent<TaskManager>();
            root.AddComponent<TimerManager>();
            root.AddComponent<DialogueManager>();
            root.AddComponent<AudioManager>();
            root.AddComponent<NotificationManager>();
            root.AddComponent<CustomizationManager>();
            root.AddComponent<ProceduralRoomBuilder>();
            root.AddComponent<UIManager>();
            root.AddComponent<InputShortcutManager>();
            root.AddComponent<AppManager>();
        }
    }
}
