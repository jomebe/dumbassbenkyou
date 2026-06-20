using System;
using UnityEngine;

namespace DumbassBenkyou
{
    public sealed class ProgressionManager : MonoBehaviour
    {
        public static ProgressionManager Instance { get; private set; }
        public event Action Changed;
        public event Action<int> LeveledUp;
        public int XpForCurrentLevel => 100 + (SaveManager.Instance.Data.level - 1) * 40;

        private void Awake() => Instance = this;

        public void CompleteFocus(int minutes)
        {
            var data = SaveManager.Instance.Data;
            data.xp += Mathf.Max(15, minutes);
            data.affection += Mathf.Max(2, minutes / 10);
            data.sessionsCompleted++;
            data.totalFocusMinutes += minutes;
            UpdateStreak(data);
            CheckLevels(data);
            SaveManager.Instance.Save(); Changed?.Invoke();
        }

        public void CompleteTask()
        {
            var data = SaveManager.Instance.Data;
            data.xp += 8; data.tasksCompleted++;
            CheckLevels(data);
            SaveManager.Instance.Save(); Changed?.Invoke();
        }

        public void CharacterInteraction()
        {
            var data = SaveManager.Instance.Data;
            data.affection = Mathf.Min(9999, data.affection + 1);
            SaveManager.Instance.Save(); Changed?.Invoke();
        }

        private void CheckLevels(SaveData data)
        {
            while (data.xp >= 100 + (data.level - 1) * 40)
            {
                data.xp -= 100 + (data.level - 1) * 40;
                data.level++;
                UnlockForLevel(data);
                LeveledUp?.Invoke(data.level);
                DialogueManager.Instance.Say("AffectionLevelUp");
                NotificationManager.Instance.Show("Level up", $"You reached level {data.level}.");
            }
        }

        private static void UnlockForLevel(SaveData data)
        {
            string unlock = data.level switch
            {
                2 => "Night",
                3 => "Rainy",
                4 => "Window",
                5 => "Soft Blue",
                6 => "Rain",
                7 => "Morning",
                8 => "Chair/Sofa",
                9 => "Stars",
                10 => "Soft Green",
                _ => $"Dialogue {data.level}"
            };
            if (!data.unlockedItems.Contains(unlock)) data.unlockedItems.Add(unlock);
        }

        private static void UpdateStreak(SaveData data)
        {
            var today = DateTime.Now.Date;
            if (!DateTime.TryParse(data.lastFocusDate, out var last)) data.currentStreak = 1;
            else if (last.Date == today) { }
            else if (last.Date == today.AddDays(-1)) data.currentStreak++;
            else data.currentStreak = 1;
            data.lastFocusDate = today.ToString("yyyy-MM-dd");
        }
    }
}

