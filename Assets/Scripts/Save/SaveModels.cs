using System;
using System.Collections.Generic;

namespace DumbassBenkyou
{
    [Serializable]
    public sealed class TaskData
    {
        public string id = Guid.NewGuid().ToString("N");
        public string title = string.Empty;
        public string priority = "normal";
        public string createdDate = string.Empty;
        public bool completed;
    }

    [Serializable]
    public sealed class AppSettingsData
    {
        public float masterVolume = 0.8f;
        public float musicVolume = 0.55f;
        public float ambienceVolume = 0.55f;
        public float uiVolume = 0.65f;
        public bool fullscreen;
        public bool vsync = true;
        public int quality = 2;
        public int resolutionIndex;
        public bool startMinimized;
        public bool loopMusic = true;
        public bool shuffleMusic;
        public float rainVolume;
        public float cafeVolume;
        public float fireplaceVolume;
        public float keyboardVolume;
        public float windVolume;
    }

    [Serializable]
    public sealed class CustomizationData
    {
        public string lighting = "Sunset";
        public string characterPosition = "Desk";
        public string uiTheme = "Warm";
        public string particles = "Dust motes";
        public string companionOutfit = "Casual";
        public string companionHair = "Hair B";
    }

    [Serializable]
    public sealed class SaveData
    {
        public int schemaVersion = 1;
        public int xp;
        public int affection;
        public int level = 1;
        public int sessionsCompleted;
        public int tasksCompleted;
        public int totalFocusMinutes;
        public int currentStreak;
        public string lastFocusDate = string.Empty;
        public List<TaskData> tasks = new List<TaskData>();
        public AppSettingsData settings = new AppSettingsData();
        public CustomizationData customization = new CustomizationData();
        public List<string> unlockedItems = new List<string> { "Sunset", "Desk", "Warm", "Dust motes", "Off" };
        public List<string> recentDialogue = new List<string>();
        public string timerMode = "Idle";
        public bool timerRunning;
        public int timerDurationSeconds = 1500;
        public int timerRemainingSeconds = 1500;
        public long timerEndUtcTicks;
    }
}
