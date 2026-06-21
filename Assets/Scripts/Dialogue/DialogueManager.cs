using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DumbassBenkyou
{
    [Serializable] public sealed class DialogueEntry { public string category; public string[] lines; }
    [Serializable] public sealed class DialogueDatabase { public DialogueEntry[] entries; }

    public sealed class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }
        public event Action<string> LineSpoken;
        private DialogueDatabase database;
        private float lastSpokenTime = -100f;
        private float nextIdleAt;

        private void Awake()
        {
            Instance = this;
            var useKo = Application.systemLanguage == SystemLanguage.Korean;
            var filename = useKo ? "dialogue_ko" : "dialogue";
            var asset = Resources.Load<TextAsset>(filename);
            if (asset == null && useKo) asset = Resources.Load<TextAsset>("dialogue"); // fallback
            database = asset ? JsonUtility.FromJson<DialogueDatabase>(asset.text) : new DialogueDatabase { entries = Array.Empty<DialogueEntry>() };
            nextIdleAt = UnityEngine.Random.Range(45f, 80f);
        }

        private void Update()
        {
            if (Time.unscaledTime < nextIdleAt || UIManager.Instance == null) return;
            nextIdleAt = Time.unscaledTime + UnityEngine.Random.Range(60f, 110f);
            var hour = DateTime.Now.Hour;
            Say(hour < 12 ? "Morning" : hour >= 21 ? "Night" : hour >= 17 ? "Evening" : "Idle");
        }

        public void Say(string category, bool force = false)
        {
            if (!force && Time.unscaledTime - lastSpokenTime < 2f) return;
            var entry = database.entries?.FirstOrDefault(item => item.category == category);
            if (entry?.lines == null || entry.lines.Length == 0) return;
            var recent = SaveManager.Instance.Data.recentDialogue;
            var available = entry.lines.Where(line => !recent.Contains(line)).ToArray();
            if (available.Length == 0) available = entry.lines;
            var line = available[UnityEngine.Random.Range(0, available.Length)];
            recent.Add(line);
            while (recent.Count > 12) recent.RemoveAt(0);
            lastSpokenTime = Time.unscaledTime;
            LineSpoken?.Invoke(line);
        }
    }
}

