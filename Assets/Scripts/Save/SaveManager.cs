using System;
using System.IO;
using UnityEngine;

namespace DumbassBenkyou
{
    [DefaultExecutionOrder(-1000)]
    public sealed class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }
        public SaveData Data { get; private set; }
        public string SavePath => Path.Combine(Application.persistentDataPath, "dumbassbenkyou.save.json");
        public event Action Saved;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Data = LoadOrCreate();
        }

        private SaveData LoadOrCreate()
        {
            if (!File.Exists(SavePath)) return new SaveData();
            try
            {
                var json = File.ReadAllText(SavePath);
                var data = JsonUtility.FromJson<SaveData>(json);
                if (data == null || data.settings == null || data.customization == null || data.tasks == null)
                    throw new InvalidDataException("The save file is incomplete.");
                if (data.customization.companionOutfit == "Nude" || string.IsNullOrEmpty(data.customization.companionOutfit))
                {
                    data.customization.companionOutfit = "Casual";
                }
                return data;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Save recovery: {exception.Message}");
                TryRestoreBackup();
                try
                {
                    if (File.Exists(SavePath)) return JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath)) ?? new SaveData();
                }
                catch { /* A clean save is safer than failing startup. */ }
                return new SaveData();
            }
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                var temp = SavePath + ".tmp";
                var backup = SavePath + ".bak";
                File.WriteAllText(temp, JsonUtility.ToJson(Data, true));
                if (File.Exists(SavePath)) File.Copy(SavePath, backup, true);
                File.Copy(temp, SavePath, true);
                File.Delete(temp);
                Saved?.Invoke();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not save dumbassbenkyou data: {exception.Message}");
            }
        }

        public void ResetData()
        {
            Data = new SaveData();
            Save();
        }

        private void TryRestoreBackup()
        {
            try
            {
                var backup = SavePath + ".bak";
                if (File.Exists(backup)) File.Copy(backup, SavePath, true);
            }
            catch (Exception exception) { Debug.LogWarning($"Backup recovery failed: {exception.Message}"); }
        }

        private void OnApplicationPause(bool paused) { if (paused) Save(); }
        private void OnApplicationQuit() => Save();
    }
}

