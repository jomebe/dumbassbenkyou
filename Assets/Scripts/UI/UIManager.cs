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
        private Text musicTitleText;
        private Text musicPlayButtonText;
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
            BuildMusicBar();
            BuildNavigation();
            BuildDialogueBubble();
            TimerManager.Instance.Changed += UpdateHud;
            TaskManager.Instance.Changed += UpdateHud;
            ProgressionManager.Instance.Changed += UpdateHud;
            AudioManager.Instance.Changed += UpdateMusicHud;
            DialogueManager.Instance.LineSpoken += ShowDialogue;
            NotificationManager.Instance.NotificationRaised += ShowToast;
            UpdateHud();
            UpdateMusicHud();
        }

        private void Update()
        {
            if (clockText == null || Time.unscaledTime < nextClockTick) return;
            nextClockTick = Time.unscaledTime + 1f;
            clockText.text = isKorean 
                ? DateTime.Now.ToString("yyyy년 MM월 dd일 (ddd) HH:mm", System.Globalization.CultureInfo.CreateSpecificCulture("ko-KR"))
                : DateTime.Now.ToString("ddd, MMM d   HH:mm");
        }

        private void BuildTopBar()
        {
            var bar = Panel(canvas.transform, "Top bar", new Vector2(22, -68), new Vector2(1236, 50), new Vector2(0, 1), new Vector2(0, 1));
            Text(bar.transform, T("dumbassbenkyou"), 20, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(16, 0), new Vector2(300, 50));
            var subtitle = Text(bar.transform, T("stay a while. do one thing."), 12, FontStyle.Italic, TextAnchor.MiddleLeft, new Vector2(238, 0), new Vector2(280, 50)); subtitle.color = WithAlpha(textColor, 0.56f);
            clockText = Text(bar.transform, isKorean 
                ? DateTime.Now.ToString("yyyy년 MM월 dd일 (ddd) HH:mm", System.Globalization.CultureInfo.CreateSpecificCulture("ko-KR"))
                : DateTime.Now.ToString("ddd, MMM d   HH:mm"), 14, FontStyle.Normal, TextAnchor.MiddleRight, new Vector2(918, 0), new Vector2(284, 50));
        }

        private void BuildTimerCard()
        {
            var card = Panel(canvas.transform, "Focus card", new Vector2(28, 24), new Vector2(560, 180), Vector2.zero, Vector2.zero);
            Text(card.transform, T("TIMER"), 11, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(22, 142), new Vector2(88, 24)).color = WithAlpha(textColor, 0.58f);
            timerModeText = Text(card.transform, T("IDLE"), 11, FontStyle.Bold, TextAnchor.MiddleRight, new Vector2(100, 142), new Vector2(62, 24)); timerModeText.color = accentColor;
            timerText = Text(card.transform, "25:00", 42, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(22, 72), new Vector2(146, 60));
            var progress = Image(card.transform, "Progress background", new Vector2(190, 132), new Vector2(344, 7), WithAlpha(textColor, 0.14f));
            progressFill = Image(progress.transform, "Progress", Vector2.zero, Vector2.zero, accentColor); progressFill.rectTransform.anchorMin = Vector2.zero; progressFill.rectTransform.anchorMax = Vector2.one; progressFill.rectTransform.offsetMin = progressFill.rectTransform.offsetMax = Vector2.zero; progressFill.type = UnityEngine.UI.Image.Type.Filled; progressFill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal; progressFill.fillAmount = 0f;
            Button(card.transform, "25 / 5", new Vector2(190, 88), new Vector2(82, 30), () => { focusMinutes = 25; breakMinutes = 5; ShowToast("Preset selected", "25 minute focus · 5 minute break"); });
            Button(card.transform, "50 / 10", new Vector2(280, 88), new Vector2(82, 30), () => { focusMinutes = 50; breakMinutes = 10; ShowToast("Preset selected", "50 minute focus · 10 minute break"); });
            var custom = Input(card.transform, "minutes", new Vector2(370, 88), new Vector2(100, 30)); custom.contentType = InputField.ContentType.IntegerNumber;
            Button(card.transform, "Set", new Vector2(478, 88), new Vector2(56, 30), () => { if (int.TryParse(custom.text, out var minutes)) { focusMinutes = Mathf.Clamp(minutes, 1, 240); ShowToast("Custom focus", $"{focusMinutes} minutes"); } });
            Button(card.transform, "Start", new Vector2(190, 38), new Vector2(74, 36), () => TimerManager.Instance.StartFocus(focusMinutes));
            var pause = Button(card.transform, "Pause", new Vector2(272, 38), new Vector2(84, 36), () => { if (TimerManager.Instance.IsRunning) TimerManager.Instance.Pause(); else TimerManager.Instance.Resume(); }); pauseButtonText = pause.GetComponentInChildren<Text>();
            Button(card.transform, "Stop", new Vector2(364, 38), new Vector2(76, 36), () => TimerManager.Instance.Stop());
            Button(card.transform, "Done", new Vector2(448, 38), new Vector2(86, 36), () => TimerManager.Instance.CompleteEarly());
            Button(card.transform, "Break", new Vector2(22, 32), new Vector2(146, 30), () => TimerManager.Instance.StartBreak(breakMinutes));
        }

        private void BuildNavigation()
        {
            var card = Panel(canvas.transform, "Navigation", new Vector2(-216, 24), new Vector2(188, 304), new Vector2(1, 0), new Vector2(1, 0));
            levelText = Text(card.transform, $"{T("LEVEL")} 1", 11, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(14, 266), new Vector2(76, 24)); levelText.color = accentColor;
            taskCountText = Text(card.transform, isKorean ? "0개 진행 중" : "0 open", 11, FontStyle.Normal, TextAnchor.MiddleRight, new Vector2(92, 266), new Vector2(80, 24)); taskCountText.color = WithAlpha(textColor, 0.64f);
            Button(card.transform, "Tasks", new Vector2(14, 218), new Vector2(160, 36), OpenTasks);
            Button(card.transform, "Sounds", new Vector2(14, 176), new Vector2(160, 36), OpenAudio);
            Button(card.transform, "Customize", new Vector2(14, 134), new Vector2(160, 36), OpenCustomization);
            Button(card.transform, "Profile", new Vector2(14, 92), new Vector2(160, 36), OpenProfile);
            Button(card.transform, "Settings", new Vector2(14, 50), new Vector2(160, 36), OpenSettings);
            Button(card.transform, "Credits", new Vector2(14, 12), new Vector2(76, 28), OpenCredits);
            Button(card.transform, "Quit", new Vector2(98, 12), new Vector2(76, 28), () => AppManager.Instance.RequestQuit());
        }

        private void BuildMusicBar()
        {
            var card = Panel(canvas.transform, "Music player", new Vector2(-230, 24), new Vector2(460, 62), new Vector2(0.5f, 0), new Vector2(0.5f, 0));
            Text(card.transform, T("MUSIC"), 10, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(14, 37), new Vector2(220, 18)).color = WithAlpha(textColor, 0.58f);
            musicTitleText = Text(card.transform, T("Loading music..."), 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(14, 8), new Vector2(220, 28));
            Button(card.transform, T("Prev"), new Vector2(244, 12), new Vector2(58, 38), () => { AudioManager.Instance.Previous(); UpdateMusicHud(); });
            var play = Button(card.transform, T("Play"), new Vector2(310, 12), new Vector2(70, 38), () => { AudioManager.Instance.ToggleMusic(); UpdateMusicHud(); });
            musicPlayButtonText = play.GetComponentInChildren<Text>();
            Button(card.transform, T("Next"), new Vector2(388, 12), new Vector2(58, 38), () => { AudioManager.Instance.Next(); UpdateMusicHud(); });
        }

        private void UpdateMusicHud()
        {
            if (musicTitleText == null || AudioManager.Instance == null) return;
            var track = AudioManager.Instance.CurrentTrackName.Replace('_', ' ');
            if (track.Length > 3 && char.IsDigit(track[0]) && char.IsDigit(track[1])) track = track.Substring(3);
            musicTitleText.text = track;
            musicPlayButtonText.text = AudioManager.Instance.IsPlaying ? T("Pause") : T("Play");
        }

        private void BuildDialogueBubble()
        {
            var bubble = Panel(canvas.transform, "Dialogue bubble", new Vector2(-270, 220), new Vector2(540, 64), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f));
            dialogueText = Text(bubble.transform, "", 16, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(22, 8), new Vector2(496, 48));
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
                    var badge = Text(row.transform, T(task.priority.ToUpperInvariant()), 10, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(500, 13), new Vector2(72, 28)); badge.color = task.priority == "high" ? new Color(0.95f, 0.48f, 0.42f) : WithAlpha(textColor, 0.62f);
                    Button(row.transform, "Edit", new Vector2(584, 10), new Vector2(68, 34), () => { editingId = id; titleInput.text = task.title; priority.value = priorityValues.IndexOf(task.priority); addButton.GetComponentInChildren<Text>().text = T("Save edit"); titleInput.ActivateInputField(); });
                    Button(row.transform, "Delete", new Vector2(660, 10), new Vector2(76, 34), () => ShowConfirmation("Delete this task?", () => { TaskManager.Instance.Delete(id); BuildTasksOverlay(showAll); }));
                }
                if (tasks.Count == 0) Text(list, T("Nothing here. The desk is suspiciously tidy."), 15, FontStyle.Italic, TextAnchor.UpperCenter, new Vector2(120, -90), new Vector2(510, 40)).color = WithAlpha(textColor, 0.55f);
            };
            addButton.onClick.AddListener(() =>
            {
                if (string.IsNullOrWhiteSpace(titleInput.text)) { ShowToast("Task needs a name", "A few words will do."); return; }
                if (editingId == null) TaskManager.Instance.Add(titleInput.text, priorityValues[priority.value]);
                else TaskManager.Instance.Edit(editingId, titleInput.text, priorityValues[priority.value]);
                editingId = null; titleInput.text = string.Empty; addButton.GetComponentInChildren<Text>().text = T("Add task"); rebuild();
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
            Text(content, T("Music: StreamingAssets/Music   ·   Ambience: StreamingAssets/Ambience"), 12, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(80, 18), new Vector2(660, 30)).color = WithAlpha(textColor, 0.52f);
        }

        public void OpenCustomization()
        {
            var overlayContent = BeginOverlay("CUSTOMIZE", "unlocks come from showing up, not grinding");
            var categories = new[]
            {
                ("Lighting", new[] { "Sunset", "Night", "Rainy", "Morning" }),
                ("Position", new[] { "Desk", "Window", "Chair/Sofa", "" }),
                ("Theme", new[] { "Warm", "Dark", "Soft Blue", "Soft Green" }),
                ("Particles", new[] { "Dust motes", "Rain", "Stars", "Off" }),
                ("Companion Outfit", new[] { "Casual", "Full", "", "" }),
                ("Companion Hair", new[] { "None", "Hair A", "Hair B", "" })
            };

            var scroll = Scroll(overlayContent, Vector2.zero, new Vector2(840, 548), out var scrollContent);
            scrollContent.sizeDelta = new Vector2(0, categories.Length * 106 + 20);

            for (var row = 0; row < categories.Length; row++)
            {
                var category = categories[row];
                var rowPanel = Panel(scrollContent, $"Category {row}", new Vector2(24, -row * 106 - 10), new Vector2(772, 96), new Vector2(0, 1), new Vector2(0, 1));
                rowPanel.GetComponent<RectTransform>().pivot = new Vector2(0, 1);

                Text(rowPanel.transform, T(category.Item1.ToUpperInvariant()), 12, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(12, 60), new Vector2(250, 28)).color = WithAlpha(textColor, 0.65f);
                for (var i = 0; i < category.Item2.Length; i++)
                {
                    var value = category.Item2[i]; var categoryName = category.Item1;
                    if (string.IsNullOrEmpty(value)) continue;
                    var unlocked = CustomizationManager.Instance.IsUnlocked(value);
                    var buttonLabel = unlocked ? T(value) : $"{T(value)} · Lv{CustomizationManager.Instance.RequiredLevel(value)}";
                    var button = Button(rowPanel.transform, buttonLabel, new Vector2(12 + i * 190, 12), new Vector2(178, 40), () => { if (CustomizationManager.Instance.TryApply(categoryName, value)) OpenCustomization(); });
                    if (!unlocked) button.image.color = WithAlpha(buttonColor, 0.5f);
                    if (IsSelected(categoryName, value)) button.image.color = accentColor;
                }
            }
        }

        private bool IsSelected(string category, string value)
        {
            var data = SaveManager.Instance.Data.customization;
            return category switch
            {
                "Lighting" => data.lighting == value,
                "Position" => data.characterPosition == value,
                "Theme" => data.uiTheme == value,
                "Particles" => data.particles == value,
                "Companion Outfit" => data.companionOutfit == value,
                "Companion Hair" => data.companionHair == value,
                _ => false
            };
        }

        public void OpenProfile()
        {
            var content = BeginOverlay("PROFILE", "the numbers are evidence, not a verdict");
            var data = SaveManager.Instance.Data;
            Text(content, $"{T("LEVEL")} {data.level}", 42, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(220, 435), new Vector2(380, 70)).color = accentColor;
            Text(content, $"{data.xp} / {ProgressionManager.Instance.XpForCurrentLevel} XP", 15, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(220, 402), new Vector2(380, 34));
            var stats = new[] {
                (T("Affection"), data.affection.ToString()),
                (T("Focus time"), isKorean ? $"{data.totalFocusMinutes / 60}시간 {data.totalFocusMinutes % 60}분" : $"{data.totalFocusMinutes / 60}h {data.totalFocusMinutes % 60}m"),
                (T("Sessions"), data.sessionsCompleted.ToString()),
                (T("Tasks done"), data.tasksCompleted.ToString()),
                (T("Current streak"), isKorean ? $"{data.currentStreak}일" : $"{data.currentStreak} days")
            };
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
            Text(content, T("Resolution"), 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(42, 282), new Vector2(130, 32));
            Dropdown(content, new List<string> { "1280 × 720", "1600 × 900", "1920 × 1080" }, settings.resolutionIndex, new Vector2(160, 282), new Vector2(190, 36)).onValueChanged.AddListener(index => ResolutionManager.Instance.SetResolution(index));
            Text(content, T("Graphics"), 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(430, 282), new Vector2(110, 32));
            Dropdown(content, new List<string> { "Low", "Medium", "High" }, Mathf.Clamp(settings.quality, 0, 2), new Vector2(530, 282), new Vector2(190, 36)).onValueChanged.AddListener(index => SettingsManager.Instance.SetQuality(index));
            Button(content, "Open data folder", new Vector2(42, 195), new Vector2(190, 42), SettingsManager.Instance.OpenDataFolder);
            Button(content, "Credits", new Vector2(242, 195), new Vector2(150, 42), OpenCredits);
            Button(content, "Reset save data", new Vector2(560, 195), new Vector2(190, 42), () => ShowConfirmation("Reset all tasks, progress, and settings? This cannot be undone.", () => { TimerManager.Instance.Stop(); SaveManager.Instance.ResetData(); SettingsManager.Instance.ApplyAll(); CustomizationManager.Instance.ApplyCurrent(); UpdateHud(); CloseTopOverlay(); ShowToast("Save reset", "A clean desk and a fresh start."); }));
            Text(content, T("Shortcuts"), 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(42, 124), new Vector2(120, 30)).color = accentColor;
            Text(content, T("Space  timer    Esc  close    Ctrl+F  fullscreen    Ctrl+T  tasks    Ctrl+C  customize    Ctrl+Q  quit"), 13, FontStyle.Normal, TextAnchor.UpperLeft, new Vector2(42, 72), new Vector2(710, 50)).color = WithAlpha(textColor, 0.68f);
        }

        public void OpenCredits()
        {
            var content = BeginOverlay("CREDITS", "made for calm focus");
            Text(content, T("dumbassbenkyou"), 35, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(160, 430), new Vector2(500, 60)).color = accentColor;
            Text(content, T("Design, code, procedural room, dialogue, and generated chime\nOriginal work created for this repository\n\nCharacter: Shibahu by 腱鞘炎の人 — CC BY 4.0 via Sketchfab\nBundled music and ambience: CC0 via OpenGameArt\nNo Chill with You assets, text, UI, models, music, or character likeness are used.\n\nFull creator credits and source links are in Docs/ATTRIBUTIONS.md."), 16, FontStyle.Normal, TextAnchor.UpperCenter, new Vector2(90, 150), new Vector2(640, 270));
            Text(content, T("Take breaks. Drink water. Your worth is not your timer streak."), 14, FontStyle.Italic, TextAnchor.MiddleCenter, new Vector2(100, 82), new Vector2(620, 40)).color = WithAlpha(textColor, 0.62f);
        }

        public void ShowConfirmation(string message, Action confirmed)
        {
            var prior = activeOverlay;
            var shade = new GameObject("Confirmation"); shade.transform.SetParent(canvas.transform, false);
            var shadeImage = shade.AddComponent<Image>(); shadeImage.color = new Color(0.02f, 0.02f, 0.03f, 0.82f); Stretch(shade.GetComponent<RectTransform>()); shade.transform.SetAsLastSibling();
            var panel = Panel(shade.transform, "Confirm card", new Vector2(-240, -120), new Vector2(480, 240), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
            Text(panel.transform, T(message), 18, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(38, 82), new Vector2(404, 112));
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
            Text(panel.transform, T(title), 25, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(24, 552), new Vector2(430, 34));
            var sub = Text(panel.transform, T(subtitle), 13, FontStyle.Italic, TextAnchor.MiddleRight, new Vector2(400, 552), new Vector2(350, 34)); sub.color = WithAlpha(textColor, 0.55f);
            Button(panel.transform, "×", new Vector2(784, 552), new Vector2(34, 34), CloseTopOverlay).GetComponentInChildren<Text>().fontSize = 22;
            var content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>(); content.SetParent(panel.transform, false); content.anchorMin = Vector2.zero; content.anchorMax = Vector2.one; content.offsetMin = new Vector2(0, 0); content.offsetMax = new Vector2(0, -52);
            return content;
        }

        private void UpdateHud()
        {
            if (timerText == null) return;
            var timer = TimerManager.Instance;
            timerText.text = $"{timer.RemainingSeconds / 60:00}:{timer.RemainingSeconds % 60:00}";
            timerModeText.text = T(timer.Mode.ToString().ToUpperInvariant());
            progressFill.fillAmount = timer.Progress;
            pauseButtonText.text = timer.IsRunning ? T("Pause") : T("Resume");
            taskCountText.text = isKorean ? $"{TaskManager.Instance.OpenCount}개 진행 중" : $"{TaskManager.Instance.OpenCount} open";
            levelText.text = $"{T("LEVEL")} {SaveManager.Instance.Data.level}";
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
            Text(toast.transform, T(title), 14, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(16, 44), new Vector2(328, 24)).color = accentColor;
            Text(toast.transform, T(message), 12, FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(16, 10), new Vector2(328, 34)).color = WithAlpha(textColor, 0.72f);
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
            var text = Text(image.transform, T(label), 13, FontStyle.Bold, TextAnchor.MiddleCenter, Vector2.zero, size); styledButtons.Add(button); return button;
        }

        private InputField Input(Transform parent, string placeholder, Vector2 position, Vector2 size)
        {
            var image = Image(parent, "Input", position, size, new Color(0.04f, 0.04f, 0.05f, 0.78f)); image.raycastTarget = true; image.sprite = roundedSprite; image.type = UnityEngine.UI.Image.Type.Sliced;
            var input = image.gameObject.AddComponent<InputField>();
            var value = Text(image.transform, "", 14, FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(12, 2), new Vector2(size.x - 24, size.y - 4)); value.supportRichText = false;
            var hint = Text(image.transform, T(placeholder), 14, FontStyle.Italic, TextAnchor.MiddleLeft, new Vector2(12, 2), new Vector2(size.x - 24, size.y - 4)); hint.color = WithAlpha(textColor, 0.38f);
            input.textComponent = value; input.placeholder = hint; input.lineType = InputField.LineType.SingleLine; input.caretColor = accentColor; return input;
        }

        private Slider LabeledSlider(Transform parent, string label, float value, Vector2 position, Action<float> changed)
        {
            Text(parent, T(label), 12, FontStyle.Bold, TextAnchor.MiddleLeft, position + new Vector2(0, 26), new Vector2(120, 24));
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
            Text(root.transform, T(label), 13, FontStyle.Bold, TextAnchor.MiddleLeft, new Vector2(34, 0), new Vector2(146, 34));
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
            itemBackground.raycastTarget = true;
            var itemCheck = Text(item, "✓", 12, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(6, 0), new Vector2(24, 32)); itemCheck.color = accentColor;
            var itemLabel = Text(item, "Option", 13, FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(34, 0), new Vector2(size.x - 42, 32));
            var itemToggle = item.GetComponent<Toggle>(); itemToggle.targetGraphic = itemBackground; itemToggle.graphic = itemCheck;
            var scroll = template.GetComponent<ScrollRect>(); scroll.viewport = viewport; scroll.content = content; scroll.horizontal = false;
            dropdown.targetGraphic = rootImage; dropdown.captionText = caption; dropdown.template = template.rectTransform; dropdown.itemText = itemLabel; dropdown.options = options.Select(option => new Dropdown.OptionData(T(option))).ToList(); dropdown.value = Mathf.Clamp(selected, 0, options.Count - 1); dropdown.RefreshShownValue(); template.gameObject.SetActive(false); return dropdown;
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

        private bool isKorean => Application.systemLanguage == SystemLanguage.Korean;

        private string T(string key)
        {
            if (!isKorean || string.IsNullOrEmpty(key)) return key;
            if (key.EndsWith(" minutes")) return key.Replace(" minutes", "분");
            if (key.StartsWith("Reach level ") && key.Contains(" to unlock "))
            {
                // Parse "Reach level X to unlock Y." -> "Y을(를) 잠금 해제하려면 레벨 X에 도달하세요."
                try
                {
                    var parts = key.Split(new[] { "Reach level ", " to unlock ", "." }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        return $"{T(parts[1])}을(를) 잠금 해제하려면 레벨 {parts[0]}에 도달해야 합니다.";
                    }
                }
                catch {}
            }
            if (key.StartsWith("You reached level "))
            {
                return $"레벨 {key.Substring(18).Replace(".", "").Trim()}에 도달했습니다.";
            }

            return key switch
            {
                "dumbassbenkyou" => "dumbassbenkyou",
                "stay a while. do one thing." => "잠시 머물며, 한 가지에 집중하세요.",
                "TIMER" => "타이머",
                "IDLE" => "대기 중",
                "FOCUS" => "집중",
                "BREAK" => "휴식",
                "Set" => "설정",
                "Start" => "시작",
                "Pause" => "일시정지",
                "Resume" => "재개",
                "Stop" => "정지",
                "Done" => "완료",
                "Break" => "휴식",
                "Tasks" => "할 일",
                "Sounds" => "소리",
                "Customize" => "꾸미기",
                "Profile" => "프로필",
                "Settings" => "설정",
                "Credits" => "크레딧",
                "Quit" => "종료",
                "TASKS / JOURNAL" => "할 일 / 저널",
                "small steps are still steps" => "작은 걸음도 결국 나아가는 길입니다",
                "Today" => "오늘",
                "All" => "전체",
                "What needs doing?" => "어떤 일을 해야 하나요?",
                "Add task" => "할 일 추가",
                "Save edit" => "수정 저장",
                "Edit" => "수정",
                "Delete" => "삭제",
                "Nothing here. The desk is suspiciously tidy." => "비어 있습니다. 책상이 의심스러울 정도로 깔끔하네요.",
                "SOUND DESK" => "사운드 믹서",
                "layer quiet sounds; use only audio you have rights to" => "잔잔한 배경음을 섞어보세요",
                "Previous" => "이전",
                "Play" => "재생",
                "Next" => "다음",
                "Loop" => "반복",
                "Shuffle" => "셔플",
                "Master" => "마스터",
                "Music" => "음악",
                "Ambience mix" => "배경음 믹스",
                "UI sounds" => "UI 효과음",
                "Rain" => "빗소리",
                "Cafe" => "카페 소음",
                "Fireplace" => "벽난로 소리",
                "Keyboard" => "키보드 소리",
                "Wind" => "바람 소리",
                "Music: StreamingAssets/Music   ·   Ambience: StreamingAssets/Ambience" => "음악: StreamingAssets/Music   ·   배경음: StreamingAssets/Ambience",
                "CUSTOMIZE" => "꾸미기",
                "unlocks come from showing up, not grinding" => "꾸준히 출석하여 새로운 조명과 테마를 잠금 해제하세요",
                "LIGHTING" => "조명",
                "POSITION" => "위치",
                "THEME" => "테마",
                "PARTICLES" => "효과",
                "COMPANION OUTFIT" => "동반자 의상",
                "COMPANION HAIR" => "동반자 헤어",
                "Sunset" => "노을",
                "Night" => "밤",
                "Rainy" => "비 오는 날",
                "Morning" => "아침",
                "Desk" => "책상",
                "Window" => "창가",
                "Chair/Sofa" => "소파/의자",
                "Warm" => "따뜻함",
                "Dark" => "어두움",
                "Soft Blue" => "부드러운 블루",
                "Soft Green" => "부드러운 그린",
                "Dust motes" => "먼지 효과",
                "Stars" => "별빛",
                "Off" => "꺼짐",
                "Nude" => "의상 없음",
                "Casual" => "평상복",
                "Full" => "외출복",
                "None" => "헤어 없음",
                "Hair A" => "헤어스타일 A",
                "Hair B" => "헤어스타일 B",
                "PROFILE" => "프로필",
                "the numbers are evidence, not a verdict" => "기록은 당신의 노력에 대한 증거입니다",
                "Affection" => "친밀도",
                "Focus time" => "집중 시간",
                "Sessions" => "세션 수",
                "Tasks done" => "완료한 일",
                "Current streak" => "연속 집중",
                "SETTINGS" => "설정",
                "quietly practical" => "차분하고 유용한 설정들",
                "Master volume" => "마스터 볼륨",
                "Music volume" => "음악 볼륨",
                "Ambience volume" => "배경음 볼륨",
                "UI sound volume" => "UI 효과음 볼륨",
                "Fullscreen" => "전체 화면",
                "VSync" => "수직 동기화",
                "Start minimized" => "최소화로 시작",
                "Resolution" => "해상도",
                "Graphics" => "그래픽",
                "Low" => "낮음",
                "Medium" => "중간",
                "High" => "높음",
                "Open data folder" => "데이터 폴더 열기",
                "Reset save data" => "데이터 초기화",
                "Reset all tasks, progress, and settings? This cannot be undone." => "모든 할 일, 진행 상황, 설정을 초기화하시겠습니까? 되돌릴 수 없습니다.",
                "Cancel" => "취소",
                "Confirm" => "확인",
                "Shortcuts" => "단축키",
                "Space  timer    Esc  close    Ctrl+F  fullscreen    Ctrl+T  tasks    Ctrl+C  customize    Ctrl+Q  quit" => "Space 타이머  ·  Esc 닫기  ·  Ctrl+F 전체화면  ·  Ctrl+T 할일  ·  Ctrl+C 꾸미기  ·  Ctrl+Q 종료",
                "CREDITS" => "크레딧",
                "made for calm focus" => "차분한 집중을 위해 제작되었습니다",
                "Take breaks. Drink water. Your worth is not your timer streak." => "중간중간 쉬면서 물을 마시세요. 당신의 가치는 스트릭 점수보다 훨씬 귀중합니다.",
                "Design, code, procedural room, dialogue, and generated chime\nOriginal work created for this repository\n\nCharacter: Shibahu by 腱鞘炎の人 — CC BY 4.0 via Sketchfab\nBundled music and ambience: CC0 via OpenGameArt\nNo Chill with You assets, text, UI, models, music, or character likeness are used.\n\nFull creator credits and source links are in Docs/ATTRIBUTIONS.md." => 
                    "디자인, 코드, 절차적 룸 빌더, 대화문 및 효과음 생성\n본 리포지토리를 위해 제작된 독창적인 작업물입니다.\n\n캐릭터: 腱鞘炎の人 제작 Shibahu — Sketchfab을 통한 CC BY 4.0\n내장 음악 및 배경음: OpenGameArt를 통한 CC0 라이선스\nChill with You의 에셋, 텍스트, UI, 모델, 음악 또는 캐릭터 유사성은 사용되지 않았습니다.\n\n전체 제작자 크레딧 및 소스 링크는 Docs/ATTRIBUTIONS.md에서 확인하실 수 있습니다.",
                "LEVEL" => "레벨",
                "Level up" => "레벨 업!",
                "Still locked" => "잠금 상태",
                "Focus complete" => "집중 완료",
                "You showed up. That counts." => "자리를 지켰군요. 그것만으로도 훌륭합니다.",
                "Save reset" => "저장 초기화",
                "A clean desk and a fresh start." => "깨끗한 책상에서 새롭게 시작합니다.",
                "Preset selected" => "프리셋 선택됨",
                "25 minute focus · 5 minute break" => "25분 집중 · 5분 휴식",
                "50 minute focus · 10 minute break" => "50분 집중 · 10분 휴식",
                "Custom focus" => "사용자 지정 집중",
                "Task needs a name" => "할 일 이름 필요",
                "A few words will do." => "몇 글자라도 적어주세요.",
                "Delete this task?" => "이 할 일을 삭제하시겠습니까?",
                "Music folder is empty" => "음악 폴더가 비어 있습니다",
                "Add .wav, .ogg, or .mp3 files in StreamingAssets/Music." => "StreamingAssets/Music 폴더에 .wav, .ogg 또는 .mp3 파일을 추가하세요.",
                "low" => "낮음",
                "normal" => "보통",
                "high" => "높음",
                "LOW" => "낮음",
                "NORMAL" => "보통",
                "HIGH" => "높음",
                "minutes" => "분",
                _ => key
            };
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(go);
        }
    }
}
