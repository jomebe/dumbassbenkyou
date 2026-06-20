using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DumbassBenkyou
{
    public sealed class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        public bool IsTyping => EventSystem.current?.currentSelectedGameObject?.GetComponent<InputField>() != null;

        private readonly List<Image> styledPanels = new List<Image>();
        private readonly List<Button> styledButtons = new List<Button>();
        private Font font;
        private Sprite roundedSprite;
        private Canvas canvas;
        private GameObject activeOverlay;
        private Text timerText;
        private Text timerModeText;
        private Text pauseButtonText;
        private Text taskCountText;
        private Text levelText;
        private Text dialogueText;
        private Text clockText;
        private Image progressFill;
        private CanvasGroup dialogueGroup;
        private Coroutine dialogueRoutine;
        private int focusMinutes = 25;
        private int breakMinutes = 5;
        private float nextClockTick;
        private Color panelColor;
        private Color accentColor;
        private Color buttonColor;
        private Color textColor;

        private void Awake() => Instance = this;

        public void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            roundedSprite = CreateRoundedSprite();
            EnsureEventSystem();
            var canvasObject = new GameObject("Cozy Desktop UI");
            canvas = canvasObject.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 10;
            var scaler = canvasObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1280f, 720f); scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            ApplyThemeColors(SaveManager.Instance.Data.customization.uiTheme);
            BuildTopBar();
            BuildTimerCard();
            BuildNavigation();
            BuildDialogueBubble();
            TimerManager.Instance.Changed += UpdateHud;
            TaskManager.Instance.Changed += UpdateHud;
            ProgressionManager.Instance.Changed += UpdateHud;
            DialogueManager.Instance.LineSpoken += ShowDialogue;
            NotificationManager.Instance.NotificationRaised += ShowToast;
            UpdateHud();
        }

        private void Update()
        {
            if (clockText == null || Time.unscaledTime < nextClockTick) return;
            nextClockTick = Time.unscaledTime + 1f;
            clockText.text = DateTime.Now.ToString("ddd, MMM d   HH:mm");
        }

        private void BuildTopBar()
        {
            var bar = Panel(canvas.transform, "Top bar", new Vector2(22, -76), new Vector2(1236, 58), new Vector2(0, 1), new Vector2(0, 1));
            Text(bar.transform, "dumbassbenkyou", 22, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(18, 0), new Vector2(320, 58));
            var subtitle = Text(bar.transform, "stay a while. do one thing.", 13, FontStyle.Italic, TextAnchor.MiddleLeft, new Vector2(250, 0), new Vector2(300, 58)); subtitle.color = WithAlpha(textColor, 0.62f);
            clockText = Text(bar.transform, DateTime.Now.ToString("ddd, MMM d   HH:mm"), 15, FontStyle.Normal, TextAnchor.MiddleRight, new Vector2(906, 0), new Vector2(300, 58));
        }

        private void BuildTimerCard()
        {
            var card = Panel(canvas.transform, "Focus card", new Vector2(28, 24), new Vector2(420, 280), Vector2.zero, Vector2.zero);
            Text(card.transform, "FOCUS DESK", 12, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(22, 234), new Vector2(170, 28)).color = WithAlpha(textColor, 0.68f);
            timerModeText = Text(card.transform, "IDLE", 13, FontStyle.Bold, TextAnchor.MiddleRight, new Vector2(270, 234), new Vector2(125, 28)); timerModeText.color = accentColor;
            timerText = Text(card.transform, "25:00", 54, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(20, 154), new Vector2(380, 76));
            var progress = Image(card.transform, "Progress background", new Vector2(24, 143), new Vector2(372, 8), WithAlpha(textColor, 0.14f));
            progressFill = Image(progress.transform, "Progress", Vector2.zero, Vector2.zero, accentColor); progressFill.rectTransform.anchorMin = Vector2.zero; progressFill.rectTransform.anchorMax = Vector2.one; progressFill.rectTransform.offsetMin = progressFill.rectTransform.offsetMax = Vector2.zero; progressFill.type = UnityEngine.UI.Image.Type.Filled; progressFill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal; progressFill.fillAmount = 0f;
            var preset25 = Button(card.transform, "25 / 5", new Vector2(24, 103), new Vector2(92, 32), () => { focusMinutes = 25; breakMinutes = 5; ShowToast("Preset selected", "25 minute focus · 5 minute break"); });
            var preset50 = Button(card.transform, "50 / 10", new Vector2(124, 103), new Vector2(92, 32), () => { focusMinutes = 50; breakMinutes = 10; ShowToast("Preset selected", "50 minute focus · 10 minute break"); });
            var custom = Input(card.transform, "custom min", new Vector2(224, 103), new Vector2(92, 32)); custom.contentType = InputField.ContentType.IntegerNumber;
            Button(card.transform, "Set", new Vector2(324, 103), new Vector2(72, 32), () => { if (int.TryParse(custom.text, out var minutes)) { focusMinutes = Mathf.Clamp(minutes, 1, 240); ShowToast("Custom focus", $"{focusMinutes} minutes"); } });
            Button(card.transform, "Start", new Vector2(24, 56), new Vector2(88, 36), () => TimerManager.Instance.StartFocus(focusMinutes));
            var pause = Button(card.transform, "Pause", new Vector2(120, 56), new Vector2(88, 36), () => { if (TimerManager.Instance.IsRunning) TimerManager.Instance.Pause(); else TimerManager.Instance.Resume(); }); pauseButtonText = pause.GetComponentInChildren<Text>();
            Button(card.transform, "Stop", new Vector2(216, 56), new Vector2(82, 36), () => TimerManager.Instance.Stop());
            Button(card.transform, "Done", new Vector2(306, 56), new Vector2(90, 36), () => TimerManager.Instance.CompleteEarly());
            Button(card.transform, "Start break", new Vector2(24, 15), new Vector2(120, 30), () => TimerManager.Instance.StartBreak(breakMinutes));
            Text(card.transform, "Space  start / pause", 12, FontStyle.Normal, TextAnchor.MiddleRight, new Vector2(174, 15), new Vector2(220, 30)).color = WithAlpha(textColor, 0.52f);
        }

        private void BuildNavigation()
        {
            var card = Panel(canvas.transform, "Navigation", new Vector2(-234, 24), new Vector2(206, 364), new Vector2(1, 0), new Vector2(1, 0));
            levelText = Text(card.transform, "LEVEL 1", 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(18, 320), new Vector2(120, 28)); levelText.color = accentColor;
            taskCountText = Text(card.transform, "0 open tasks", 13, FontStyle.Normal, TextAnchor.MiddleRight, new Vector2(90, 320), new Vector2(98, 28));
            Button(card.transform, "Tasks  Ctrl+T", new Vector2(16, 264), new Vector2(174, 42), OpenTasks);
            Button(card.transform, "Sounds", new Vector2(16, 214), new Vector2(174, 42), OpenAudio);
            Button(card.transform, "Customize  Ctrl+C", new Vector2(16, 164), new Vector2(174, 42), OpenCustomization);
            Button(card.transform, "Profile", new Vector2(16, 114), new Vector2(174, 42), OpenProfile);
            Button(card.transform, "Settings  Ctrl+S", new Vector2(16, 64), new Vector2(174, 42), OpenSettings);
            Button(card.transform, "?", new Vector2(16, 16), new Vector2(42, 32), OpenCredits);
            Button(card.transform, "Quit", new Vector2(68, 16), new Vector2(122, 32), () => AppManager.Instance.RequestQuit());
        }

        private void BuildDialogueBubble()
        {
            var bubble = Panel(canvas.transform, "Dialogue bubble", new Vector2(-295, 92), new Vector2(560, 76), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));
            dialogueText = Text(bubble.transform, "", 17, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(24, 10), new Vector2(512, 56));
            dialogueGroup = bubble.AddComponent<CanvasGroup>(); dialogueGroup.alpha = 0f; dialogueGroup.blocksRaycasts = false;
        }

        public void OpenTasks() => BuildTasksOverlay(false);

        private void BuildTasksOverlay(bool showAll)
        {
            var content = BeginOverlay("TASKS / JOURNAL", "small steps are still steps");
            var today = Button(content, "Today", new Vector2(24, 510), new Vector2(90, 34), () => BuildTasksOverlay(false));
            var all = Button(content, "All", new Vector2(122, 510), new Vector2(90, 34), () => BuildTasksOverlay(true));
            (showAll ? all : today).image.color = accentColor;
            var titleInput = Input(content, "What needs doing?", new Vector2(24, 461), new Vector2(510, 38));
            var priorityValues = new List<string> { "low", "normal", "high" };
            var priority = Dropdown(content, priorityValues, 1, new Vector2(544, 461), new Vector2(130, 38));
            var addButton = Button(content, "Add task", new Vector2(684, 461), new Vector2(112, 38), null);
            string editingId = null;
            Action rebuild = null;
            var scroll = Scroll(content, new Vector2(24, 24), new Vector2(772, 422), out var list);
            rebuild = () =>
            {
                foreach (Transform child in list) Destroy(child.gameObject);
                var tasks = SaveManager.Instance.Data.tasks.Where(task => showAll || task.createdDate == DateTime.Now.ToString("yyyy-MM-dd")).OrderBy(task => task.completed).ThenByDescending(task => task.priority == "high").ToList();
                list.sizeDelta = new Vector2(0, Mathf.Max(400, tasks.Count * 62));
                for (var i = 0; i < tasks.Count; i++)
                {
                    var task = tasks[i]; var id = task.id;
                    var row = Panel(list, $"Task {i}", new Vector2(0, -i * 62), new Vector2(748, 54), new Vector2(0, 1), new Vector2(0, 1));
                    row.GetComponent<RectTransform>().pivot = new Vector2(0, 1);
                    var check = Button(row.transform, task.completed ? "✓" : "○", new Vector2(10, 9), new Vector2(36, 36), () => { TaskManager.Instance.ToggleComplete(id); BuildTasksOverlay(showAll); }); check.GetComponentInChildren<Text>().fontSize = 20;
                    var label = Text(row.transform, task.title, 15, task.completed ? FontStyle.Italic : FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(56, 8), new Vector2(440, 38)); label.color = task.completed ? WithAlpha(textColor, 0.48f) : textColor;
                    var badge = Text(row.transform, task.priority.ToUpperInvariant(), 10, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(500, 13), new Vector2(72, 28)); badge.color = task.priority == "high" ? new Color(0.95f, 0.48f, 0.42f) : WithAlpha(textColor, 0.62f);
                    Button(row.transform, "Edit", new Vector2(584, 10), new Vector2(68, 34), () => { editingId = id; titleInput.text = task.title; priority.value = priorityValues.IndexOf(task.priority); addButton.GetComponentInChildren<Text>().text = "Save edit"; titleInput.ActivateInputField(); });
                    Button(row.transform, "Delete", new Vector2(660, 10), new Vector2(76, 34), () => ShowConfirmation("Delete this task?", () => { TaskManager.Instance.Delete(id); BuildTasksOverlay(showAll); }));
                }
                if (tasks.Count == 0) Text(list, "Nothing here. The desk is suspiciously tidy.", 15, FontStyle.Italic, TextAnchor.UpperCenter, new Vector2(120, -90), new Vector2(510, 40)).color = WithAlpha(textColor, 0.55f);
            };
            addButton.onClick.AddListener(() =>
            {
                if (string.IsNullOrWhiteSpace(titleInput.text)) { ShowToast("Task needs a name", "A few words will do."); return; }
                if (editingId == null) TaskManager.Instance.Add(titleInput.text, priorityValues[priority.value]);
                else TaskManager.Instance.Edit(editingId, titleInput.text, priorityValues[priority.value]);
                editingId = null; titleInput.text = string.Empty; addButton.GetComponentInChildren<Text>().text = "Add task"; rebuild();
            });
            rebuild(); scroll.verticalNormalizedPosition = 1f;
        }

        public void OpenAudio()
        {
            var content = BeginOverlay("SOUND DESK", "layer quiet sounds; use only audio you have rights to");
            var track = Text(content, AudioManager.Instance.CurrentTrackName, 19, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(80, 490), new Vector2(660, 42));
            Button(content, "Previous", new Vector2(205, 438), new Vector2(120, 38), () => { AudioManager.Instance.Previous(); track.text = AudioManager.Instance.CurrentTrackName; });
            Button(content, AudioManager.Instance.IsPlaying ? "Pause" : "Play", new Vector2(335, 438), new Vector2(120, 38), () => { AudioManager.Instance.ToggleMusic(); OpenAudio(); });
            Button(content, "Next", new Vector2(465, 438), new Vector2(120, 38), () => { AudioManager.Instance.Next(); track.text = AudioManager.Instance.CurrentTrackName; });
            var settings = SaveManager.Instance.Data.settings;
            Toggle(content, "Loop", settings.loopMusic, new Vector2(260, 395), value => AudioManager.Instance.SetLoop(value));
            Toggle(content, "Shuffle", settings.shuffleMusic, new Vector2(430, 395), value => AudioManager.Instance.SetShuffle(value));
            LabeledSlider(content, "Master", settings.masterVolume, new Vector2(50, 350), value => SettingsManager.Instance.SetMaster(value));
            LabeledSlider(content, "Music", settings.musicVolume, new Vector2(430, 350), value => SettingsManager.Instance.SetMusic(value));
            LabeledSlider(content, "Ambience mix", settings.ambienceVolume, new Vector2(50, 292), value => SettingsManager.Instance.SetAmbience(value));
            LabeledSlider(content, "UI sounds", settings.uiVolume, new Vector2(430, 292), value => SettingsManager.Instance.SetUi(value));
            var names = new[] { "Rain", "Cafe", "Fireplace", "Keyboard", "Wind" };
            for (var i = 0; i < names.Length; i++)
            {
                var name = names[i];
                LabeledSlider(content, name, AudioManager.Instance.GetAmbientVolume(name), new Vector2(50 + (i % 2) * 380, 220 - (i / 2) * 58), value => AudioManager.Instance.SetAmbientVolume(name, value));
            }
            Text(content, "Music: StreamingAssets/Music   ·   Ambience: StreamingAssets/Ambience", 12, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(80, 18), new Vector2(660, 30)).color = WithAlpha(textColor, 0.52f);
        }

        public void OpenCustomization()
        {
            var content = BeginOverlay("CUSTOMIZE", "unlocks come from showing up, not grinding");
            var categories = new[]
            {
                ("Lighting", new[] { "Sunset", "Night", "Rainy", "Morning" }),
                ("Position", new[] { "Desk", "Window", "Chair/Sofa" }),
                ("Theme", new[] { "Warm", "Dark", "Soft Blue", "Soft Green" }),
                ("Particles", new[] { "Dust motes", "Rain", "Stars", "Off" })
            };
            for (var row = 0; row < categories.Length; row++)
            {
                var category = categories[row];
                Text(content, category.Item1.ToUpperInvariant(), 12, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(28, 474 - row * 112), new Vector2(140, 28)).color = WithAlpha(textColor, 0.65f);
                for (var i = 0; i < category.Item2.Length; i++)
                {
                    var value = category.Item2[i]; var categoryName = category.Item1;
                    var unlocked = CustomizationManager.Instance.IsUnlocked(value);
                    var buttonLabel = unlocked ? value : $"{value} · Lv{CustomizationManager.Instance.RequiredLevel(value)}";
                    var button = Button(content, buttonLabel, new Vector2(28 + i * 190, 430 - row * 112), new Vector2(178, 40), () => { if (CustomizationManager.Instance.TryApply(categoryName, value)) OpenCustomization(); });
                    if (!unlocked) button.image.color = WithAlpha(buttonColor, 0.5f);
                    if (IsSelected(categoryName, value)) button.image.color = accentColor;
                }
            }
        }

        private bool IsSelected(string category, string value)
        {
            var data = SaveManager.Instance.Data.customization;
            return category switch { "Lighting" => data.lighting == value, "Position" => data.characterPosition == value, "Theme" => data.uiTheme == value, _ => data.particles == value };
        }

        public void OpenProfile()
        {
            var content = BeginOverlay("PROFILE", "the numbers are evidence, not a verdict");
            var data = SaveManager.Instance.Data;
            Text(content, $"LEVEL {data.level}", 42, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(220, 435), new Vector2(380, 70)).color = accentColor;
            Text(content, $"{data.xp} / {ProgressionManager.Instance.XpForCurrentLevel} XP", 15, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(220, 402), new Vector2(380, 34));
            var stats = new[] { ("Affection", data.affection.ToString()), ("Focus time", $"{data.totalFocusMinutes / 60}h {data.totalFocusMinutes % 60}m"), ("Sessions", data.sessionsCompleted.ToString()), ("Tasks done", data.tasksCompleted.ToString()), ("Current streak", $"{data.currentStreak} days") };
            for (var i = 0; i < stats.Length; i++)
            {
                var box = Panel(content, stats[i].Item1, new Vector2(105 + (i % 2) * 310, 300 - (i / 2) * 102), new Vector2(290, 82));
                Text(box.transform, stats[i].Item1.ToUpperInvariant(), 11, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(16, 45), new Vector2(180, 24)).color = WithAlpha(textColor, 0.58f);
                Text(box.transform, stats[i].Item2, 24, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(16, 10), new Vector2(250, 34));
            }
        }

        public void OpenSettings()
        {
            var content = BeginOverlay("SETTINGS", "quietly practical");
            var settings = SaveManager.Instance.Data.settings;
            LabeledSlider(content, "Master volume", settings.masterVolume, new Vector2(42, 475), value => SettingsManager.Instance.SetMaster(value));
            LabeledSlider(content, "Music volume", settings.musicVolume, new Vector2(430, 475), value => SettingsManager.Instance.SetMusic(value));
            LabeledSlider(content, "Ambience volume", settings.ambienceVolume, new Vector2(42, 415), value => SettingsManager.Instance.SetAmbience(value));
            LabeledSlider(content, "UI sound volume", settings.uiVolume, new Vector2(430, 415), value => SettingsManager.Instance.SetUi(value));
            Toggle(content, "Fullscreen", settings.fullscreen, new Vector2(42, 340), value => { if (value != SaveManager.Instance.Data.settings.fullscreen) ResolutionManager.Instance.ToggleFullscreen(); });
            Toggle(content, "VSync", settings.vsync, new Vector2(250, 340), value => SettingsManager.Instance.SetVsync(value));
            Toggle(content, "Start minimized", settings.startMinimized, new Vector2(430, 340), value => SettingsManager.Instance.SetStartMinimized(value));
            Text(content, "Resolution", 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(42, 282), new Vector2(130, 32));
            Dropdown(content, new List<string> { "1280 × 720", "1600 × 900", "1920 × 1080" }, settings.resolutionIndex, new Vector2(160, 282), new Vector2(190, 36)).onValueChanged.AddListener(index => ResolutionManager.Instance.SetResolution(index));
            Text(content, "Graphics", 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(430, 282), new Vector2(110, 32));
            Dropdown(content, new List<string> { "Low", "Medium", "High" }, Mathf.Clamp(settings.quality, 0, 2), new Vector2(530, 282), new Vector2(190, 36)).onValueChanged.AddListener(index => SettingsManager.Instance.SetQuality(index));
            Button(content, "Open data folder", new Vector2(42, 195), new Vector2(190, 42), SettingsManager.Instance.OpenDataFolder);
            Button(content, "Credits", new Vector2(242, 195), new Vector2(150, 42), OpenCredits);
            Button(content, "Reset save data", new Vector2(560, 195), new Vector2(190, 42), () => ShowConfirmation("Reset all tasks, progress, and settings? This cannot be undone.", () => { TimerManager.Instance.Stop(); SaveManager.Instance.ResetData(); SettingsManager.Instance.ApplyAll(); CustomizationManager.Instance.ApplyCurrent(); UpdateHud(); CloseTopOverlay(); ShowToast("Save reset", "A clean desk and a fresh start."); }));
            Text(content, "Shortcuts", 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(42, 124), new Vector2(120, 30)).color = accentColor;
            Text(content, "Space  timer    Esc  close    Ctrl+F  fullscreen    Ctrl+T  tasks    Ctrl+C  customize    Ctrl+Q  quit", 13, FontStyle.Normal, TextAnchor.UpperLeft, new Vector2(42, 72), new Vector2(710, 50)).color = WithAlpha(textColor, 0.68f);
        }

        public void OpenCredits()
        {
            var content = BeginOverlay("CREDITS", "made for calm focus");
            Text(content, "dumbassbenkyou", 35, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(160, 430), new Vector2(500, 60)).color = accentColor;
            Text(content, "Design, code, procedural room, character, dialogue, and generated chime\nOriginal work created for this repository\n\nBuilt with Unity 6000.4.6f1\nNo external art, character, music, or commercial app assets are included.\nNo Chill with You assets, text, UI, models, music, or character likeness are used.\n\nAdd only audio you have permission to use. Full licensing notes are in Docs/ATTRIBUTIONS.md.", 16, FontStyle.Normal, TextAnchor.UpperCenter, new Vector2(90, 150), new Vector2(640, 270));
            Text(content, "Take breaks. Drink water. Your worth is not your timer streak.", 14, FontStyle.Italic, TextAnchor.MiddleCenter, new Vector2(100, 82), new Vector2(620, 40)).color = WithAlpha(textColor, 0.62f);
        }

        public void ShowConfirmation(string message, Action confirmed)
        {
            var prior = activeOverlay;
            var shade = new GameObject("Confirmation"); shade.transform.SetParent(canvas.transform, false);
            var shadeImage = shade.AddComponent<Image>(); shadeImage.color = new Color(0.02f, 0.02f, 0.03f, 0.82f); Stretch(shade.GetComponent<RectTransform>()); shade.transform.SetAsLastSibling();
            var panel = Panel(shade.transform, "Confirm card", new Vector2(-240, -120), new Vector2(480, 240), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            Text(panel.transform, message, 18, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(38, 82), new Vector2(404, 112));
            Button(panel.transform, "Cancel", new Vector2(56, 34), new Vector2(160, 40), () => { Destroy(shade); activeOverlay = prior; });
            Button(panel.transform, "Confirm", new Vector2(264, 34), new Vector2(160, 40), () => { Destroy(shade); activeOverlay = prior; confirmed(); });
            activeOverlay = shade;
        }

        public void CloseTopOverlay()
        {
            if (activeOverlay == null) return;
            Destroy(activeOverlay); activeOverlay = null;
        }

        private RectTransform BeginOverlay(string title, string subtitle)
        {
            CloseTopOverlay();
            activeOverlay = new GameObject(title + " Overlay"); activeOverlay.transform.SetParent(canvas.transform, false);
            var shade = activeOverlay.AddComponent<Image>(); shade.color = new Color(0.02f, 0.02f, 0.03f, 0.74f); Stretch(activeOverlay.GetComponent<RectTransform>());
            var panel = Panel(activeOverlay.transform, title, new Vector2(-420, -300), new Vector2(840, 600), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            Text(panel.transform, title, 25, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(24, 552), new Vector2(430, 34));
            var sub = Text(panel.transform, subtitle, 13, FontStyle.Italic, TextAnchor.MiddleRight, new Vector2(400, 552), new Vector2(350, 34)); sub.color = WithAlpha(textColor, 0.55f);
            Button(panel.transform, "×", new Vector2(784, 552), new Vector2(34, 34), CloseTopOverlay).GetComponentInChildren<Text>().fontSize = 22;
            var content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>(); content.SetParent(panel.transform, false); content.anchorMin = Vector2.zero; content.anchorMax = Vector2.one; content.offsetMin = new Vector2(0, 0); content.offsetMax = new Vector2(0, -52);
            return content;
        }

        private void UpdateHud()
        {
            if (timerText == null) return;
            var timer = TimerManager.Instance;
            timerText.text = $"{timer.RemainingSeconds / 60:00}:{timer.RemainingSeconds % 60:00}";
            timerModeText.text = timer.Mode.ToString().ToUpperInvariant();
            progressFill.fillAmount = timer.Progress;
            pauseButtonText.text = timer.IsRunning ? "Pause" : "Resume";
            taskCountText.text = $"{TaskManager.Instance.OpenCount} open";
            levelText.text = $"LEVEL {SaveManager.Instance.Data.level}";
        }

        private void ShowDialogue(string line)
        {
            if (dialogueRoutine != null) StopCoroutine(dialogueRoutine);
            dialogueRoutine = StartCoroutine(DialogueAnimation(line));
            var emotion = line.Contains("!") ? CompanionEmotion.Happy : line.Contains("rest") || line.Contains("sleep") ? CompanionEmotion.Sleepy : CompanionEmotion.Encouraging;
            ProceduralRoomBuilder.Instance.Companion.SetEmotion(emotion);
        }

        private IEnumerator DialogueAnimation(string line)
        {
            dialogueText.text = line;
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime * 5f) { dialogueGroup.alpha = t; yield return null; }
            dialogueGroup.alpha = 1f; yield return new WaitForSecondsRealtime(5.2f);
            for (var t = 1f; t > 0f; t -= Time.unscaledDeltaTime * 3f) { dialogueGroup.alpha = t; yield return null; }
            dialogueGroup.alpha = 0f;
        }

        public void ShowToast(string title, string message)
        {
            if (canvas == null) return;
            var toast = Panel(canvas.transform, "Toast", new Vector2(-390, -106), new Vector2(360, 82), Vector2.one, Vector2.one);
            toast.transform.SetAsLastSibling();
            Text(toast.transform, title, 14, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(16, 44), new Vector2(328, 24)).color = accentColor;
            Text(toast.transform, message, 12, FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(16, 10), new Vector2(328, 34)).color = WithAlpha(textColor, 0.72f);
            StartCoroutine(DestroyAfter(toast, 4f));
        }

        private IEnumerator DestroyAfter(GameObject target, float seconds) { yield return new WaitForSecondsRealtime(seconds); if (target) Destroy(target); }

        public void ApplyTheme(string theme)
        {
            ApplyThemeColors(theme);
            foreach (var image in styledPanels.Where(item => item)) image.color = panelColor;
            foreach (var button in styledButtons.Where(item => item)) { button.image.color = buttonColor; var colors = button.colors; colors.highlightedColor = Color.Lerp(buttonColor, accentColor, 0.35f); button.colors = colors; }
            UpdateHud();
        }

        private void ApplyThemeColors(string theme)
        {
            switch (theme)
            {
                case "Dark": panelColor = new Color(0.075f, 0.075f, 0.09f, 0.95f); accentColor = new Color(0.82f, 0.58f, 0.38f); buttonColor = new Color(0.13f, 0.13f, 0.16f); textColor = new Color(0.92f, 0.90f, 0.88f); break;
                case "Soft Blue": panelColor = new Color(0.10f, 0.15f, 0.20f, 0.94f); accentColor = new Color(0.48f, 0.72f, 0.88f); buttonColor = new Color(0.15f, 0.23f, 0.30f); textColor = new Color(0.90f, 0.95f, 0.98f); break;
                case "Soft Green": panelColor = new Color(0.11f, 0.17f, 0.15f, 0.94f); accentColor = new Color(0.53f, 0.78f, 0.62f); buttonColor = new Color(0.16f, 0.25f, 0.21f); textColor = new Color(0.92f, 0.97f, 0.93f); break;
                default: panelColor = new Color(0.14f, 0.105f, 0.105f, 0.94f); accentColor = new Color(0.95f, 0.62f, 0.38f); buttonColor = new Color(0.23f, 0.16f, 0.16f); textColor = new Color(0.96f, 0.91f, 0.84f); break;
            }
        }

        private GameObject Panel(Transform parent, string title, Vector2 position, Vector2 size, Vector2? anchorMin = null, Vector2? anchorMax = null)
        {
            var image = Image(parent, title, position, size, panelColor, anchorMin, anchorMax); image.sprite = roundedSprite; image.type = UnityEngine.UI.Image.Type.Sliced; styledPanels.Add(image); return image.gameObject;
        }

        private Image Image(Transform parent, string title, Vector2 position, Vector2 size, Color color, Vector2? anchorMin = null, Vector2? anchorMax = null)
        {
            var go = new GameObject(title, typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>(); rect.anchorMin = anchorMin ?? Vector2.zero; rect.anchorMax = anchorMax ?? Vector2.zero; rect.pivot = Vector2.zero; rect.anchoredPosition = position; rect.sizeDelta = size;
            var image = go.GetComponent<Image>(); image.color = color; image.raycastTarget = false; return image;
        }

        private Text Text(Transform parent, string value, int size, FontStyle style, TextAnchor alignment, Vector2 position, Vector2 dimensions)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero; rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            var text = go.GetComponent<Text>(); text.font = font; text.text = value; text.fontSize = size; text.fontStyle = style; text.alignment = alignment; text.color = textColor; text.raycastTarget = false; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Truncate; return text;
        }

        private Button Button(Transform parent, string label, Vector2 position, Vector2 size, Action clicked)
        {
            var image = Image(parent, label + " button", position, size, buttonColor); image.raycastTarget = true; image.sprite = roundedSprite; image.type = UnityEngine.UI.Image.Type.Sliced;
            var button = image.gameObject.AddComponent<Button>(); if (clicked != null) button.onClick.AddListener(() => clicked());
            var colors = button.colors; colors.normalColor = buttonColor; colors.highlightedColor = Color.Lerp(buttonColor, accentColor, 0.32f); colors.pressedColor = Color.Lerp(buttonColor, Color.black, 0.25f); colors.selectedColor = colors.highlightedColor; button.colors = colors;
            var text = Text(image.transform, label, 13, FontStyle.Bold, TextAnchor.MiddleCenter, Vector2.zero, size); styledButtons.Add(button); return button;
        }

        private InputField Input(Transform parent, string placeholder, Vector2 position, Vector2 size)
        {
            var image = Image(parent, "Input", position, size, new Color(0.04f, 0.04f, 0.05f, 0.78f)); image.raycastTarget = true; image.sprite = roundedSprite; image.type = UnityEngine.UI.Image.Type.Sliced;
            var input = image.gameObject.AddComponent<InputField>();
            var value = Text(image.transform, "", 14, FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(12, 2), new Vector2(size.x - 24, size.y - 4)); value.supportRichText = false;
            var hint = Text(image.transform, placeholder, 14, FontStyle.Italic, TextAnchor.MiddleLeft, new Vector2(12, 2), new Vector2(size.x - 24, size.y - 4)); hint.color = WithAlpha(textColor, 0.38f);
            input.textComponent = value; input.placeholder = hint; input.lineType = InputField.LineType.SingleLine; input.caretColor = accentColor; return input;
        }

        private Slider LabeledSlider(Transform parent, string label, float value, Vector2 position, Action<float> changed)
        {
            Text(parent, label, 12, FontStyle.Bold, TextAnchor.MiddleLeft, position + new Vector2(0, 26), new Vector2(120, 24));
            var root = new GameObject(label + " Slider", typeof(RectTransform), typeof(Slider)); root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero; rect.anchoredPosition = position; rect.sizeDelta = new Vector2(330, 24);
            var background = Image(root.transform, "Background", new Vector2(0, 8), new Vector2(330, 8), WithAlpha(textColor, 0.16f)); background.rectTransform.anchorMin = background.rectTransform.anchorMax = background.rectTransform.pivot = Vector2.zero;
            var fillArea = new GameObject("Fill Area", typeof(RectTransform)).GetComponent<RectTransform>(); fillArea.SetParent(root.transform, false); fillArea.anchorMin = Vector2.zero; fillArea.anchorMax = Vector2.one; fillArea.offsetMin = Vector2.zero; fillArea.offsetMax = new Vector2(-10, 0);
            var fill = Image(fillArea, "Fill", Vector2.zero, Vector2.zero, accentColor);
            fill.rectTransform.anchorMin = new Vector2(0f, 0.5f); fill.rectTransform.anchorMax = new Vector2(1f, 0.5f); fill.rectTransform.pivot = new Vector2(0f, 0.5f); fill.rectTransform.anchoredPosition = Vector2.zero; fill.rectTransform.sizeDelta = new Vector2(0f, 8f);
            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform)).GetComponent<RectTransform>(); handleArea.SetParent(root.transform, false); handleArea.anchorMin = Vector2.zero; handleArea.anchorMax = Vector2.one; handleArea.offsetMin = handleArea.offsetMax = Vector2.zero;
            var handle = Image(handleArea, "Handle", Vector2.zero, new Vector2(18, 18), accentColor); handle.raycastTarget = true; handle.rectTransform.anchorMin = handle.rectTransform.anchorMax = new Vector2(0, 0.5f); handle.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            var slider = root.GetComponent<Slider>(); slider.fillRect = fill.rectTransform; slider.handleRect = handle.rectTransform; slider.targetGraphic = handle; slider.minValue = 0; slider.maxValue = 1; slider.value = value; slider.onValueChanged.AddListener(v => changed(v)); return slider;
        }

        private Toggle Toggle(Transform parent, string label, bool value, Vector2 position, Action<bool> changed)
        {
            var root = new GameObject(label + " Toggle", typeof(RectTransform), typeof(Toggle)); root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero; rect.anchoredPosition = position; rect.sizeDelta = new Vector2(180, 34);
            var box = Image(root.transform, "Box", new Vector2(0, 5), new Vector2(24, 24), buttonColor); box.raycastTarget = true; box.sprite = roundedSprite; box.type = UnityEngine.UI.Image.Type.Sliced;
            var check = Image(box.transform, "Check", new Vector2(5, 5), new Vector2(14, 14), accentColor); check.sprite = roundedSprite; check.type = UnityEngine.UI.Image.Type.Sliced;
            Text(root.transform, label, 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(34, 0), new Vector2(146, 34));
            var toggle = root.GetComponent<Toggle>(); toggle.targetGraphic = box; toggle.graphic = check; toggle.isOn = value; toggle.onValueChanged.AddListener(v => changed(v)); return toggle;
        }

        private Dropdown Dropdown(Transform parent, List<string> options, int selected, Vector2 position, Vector2 size)
        {
            var rootImage = Image(parent, "Dropdown", position, size, buttonColor); rootImage.raycastTarget = true; rootImage.sprite = roundedSprite; rootImage.type = UnityEngine.UI.Image.Type.Sliced;
            var dropdown = rootImage.gameObject.AddComponent<Dropdown>();
            var caption = Text(rootImage.transform, "", 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(12, 0), new Vector2(size.x - 36, size.y));
            Text(rootImage.transform, "▾", 14, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(size.x - 30, 0), new Vector2(26, size.y));
            var template = Image(rootImage.transform, "Template", new Vector2(0, -Mathf.Min(160, options.Count * 32)), new Vector2(size.x, Mathf.Min(160, options.Count * 32)), panelColor); template.raycastTarget = true; template.sprite = roundedSprite; template.type = UnityEngine.UI.Image.Type.Sliced;
            template.rectTransform.pivot = new Vector2(0, 0); template.gameObject.AddComponent<ScrollRect>();
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D)).GetComponent<RectTransform>(); viewport.SetParent(template.transform, false); Stretch(viewport); viewport.GetComponent<Image>().color = Color.clear;
            var content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>(); content.SetParent(viewport, false); content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1); content.sizeDelta = new Vector2(0, options.Count * 32);
            var item = new GameObject("Item", typeof(RectTransform), typeof(Toggle)).GetComponent<RectTransform>(); item.SetParent(content, false); item.anchorMin = new Vector2(0, 1); item.anchorMax = new Vector2(1, 1); item.pivot = new Vector2(0.5f, 1); item.sizeDelta = new Vector2(0, 32);
            var itemBackground = Image(item, "Item Background", Vector2.zero, Vector2.zero, WithAlpha(accentColor, 0.22f)); Stretch(itemBackground.rectTransform);
            var itemCheck = Text(item, "✓", 12, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(6, 0), new Vector2(24, 32)); itemCheck.color = accentColor;
            var itemLabel = Text(item, "Option", 13, FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(34, 0), new Vector2(size.x - 42, 32));
            var itemToggle = item.GetComponent<Toggle>(); itemToggle.targetGraphic = itemBackground; itemToggle.graphic = itemCheck;
            var scroll = template.GetComponent<ScrollRect>(); scroll.viewport = viewport; scroll.content = content; scroll.horizontal = false;
            dropdown.targetGraphic = rootImage; dropdown.captionText = caption; dropdown.template = template.rectTransform; dropdown.itemText = itemLabel; dropdown.options = options.Select(option => new Dropdown.OptionData(option)).ToList(); dropdown.value = Mathf.Clamp(selected, 0, options.Count - 1); dropdown.RefreshShownValue(); template.gameObject.SetActive(false); return dropdown;
        }

        private ScrollRect Scroll(Transform parent, Vector2 position, Vector2 size, out RectTransform content)
        {
            var root = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image), typeof(RectMask2D)); root.transform.SetParent(parent, false);
            var rect = root.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero; rect.anchoredPosition = position; rect.sizeDelta = size; root.GetComponent<Image>().color = new Color(0, 0, 0, 0.08f);
            content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>(); content.SetParent(root.transform, false); content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1); content.anchoredPosition = Vector2.zero;
            var scroll = root.GetComponent<ScrollRect>(); scroll.content = content; scroll.viewport = rect; scroll.horizontal = false; scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 28f; return scroll;
        }

        private static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
        private static Color WithAlpha(Color color, float alpha) { color.a = alpha; return color; }

        private Sprite CreateRoundedSprite()
        {
            const int size = 64; const float radius = 14f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Original rounded UI texture", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++) for (var x = 0; x < size; x++)
            {
                var dx = Mathf.Max(radius - x, 0, x - (size - 1 - radius));
                var dy = Mathf.Max(radius - y, 0, y - (size - 1 - radius));
                var alpha = dx * dx + dy * dy <= radius * radius ? (byte)255 : (byte)0;
                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
            texture.SetPixels32(pixels); texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(16, 16, 16, 16));
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(go);
        }
    }
}
