using System;
using UnityEngine;

namespace DumbassBenkyou
{
    public enum TimerMode { Idle, Focus, Break }

    public sealed class TimerManager : MonoBehaviour
    {
        public static TimerManager Instance { get; private set; }
        public event Action Changed;
        public event Action Completed;
        public TimerMode Mode { get; private set; } = TimerMode.Idle;
        public bool IsRunning { get; private set; }
        public bool IsActive => Mode != TimerMode.Idle;
        public int DurationSeconds { get; private set; } = 1500;
        public int RemainingSeconds { get; private set; } = 1500;
        public float Progress => DurationSeconds <= 0 ? 0f : 1f - RemainingSeconds / (float)DurationSeconds;
        private double endUtcSeconds;
        private float nextTick;

        private void Awake() => Instance = this;

        public void StartFocus(int minutes)
        {
            DurationSeconds = Mathf.Clamp(minutes, 1, 240) * 60;
            RemainingSeconds = DurationSeconds;
            Mode = TimerMode.Focus;
            ResumeInternal();
            DialogueManager.Instance.Say("FocusStarted");
        }

        public void StartBreak(int minutes)
        {
            DurationSeconds = Mathf.Clamp(minutes, 1, 60) * 60;
            RemainingSeconds = DurationSeconds;
            Mode = TimerMode.Break;
            ResumeInternal();
            DialogueManager.Instance.Say("BreakStarted");
        }

        public void Pause()
        {
            if (!IsRunning) return;
            RefreshRemaining();
            IsRunning = false;
            Persist();
            DialogueManager.Instance.Say("FocusPaused");
            Changed?.Invoke();
        }

        public void Resume()
        {
            if (!IsActive || IsRunning) return;
            ResumeInternal();
            DialogueManager.Instance.Say("FocusResumed");
        }

        public void Stop()
        {
            IsRunning = false;
            Mode = TimerMode.Idle;
            RemainingSeconds = DurationSeconds;
            Persist(); Changed?.Invoke();
        }

        public void CompleteEarly()
        {
            if (!IsActive) return;
            Finish();
        }

        public void Toggle()
        {
            if (!IsActive) StartFocus(25);
            else if (IsRunning) Pause();
            else Resume();
        }

        public void RestoreTimer()
        {
            var data = SaveManager.Instance.Data;
            Enum.TryParse(data.timerMode, out TimerMode restoredMode);
            Mode = restoredMode;
            DurationSeconds = Mathf.Max(60, data.timerDurationSeconds);
            RemainingSeconds = Mathf.Clamp(data.timerRemainingSeconds, 0, DurationSeconds);
            IsRunning = data.timerRunning && Mode != TimerMode.Idle;
            if (IsRunning)
            {
                endUtcSeconds = new DateTime(data.timerEndUtcTicks, DateTimeKind.Utc).Subtract(DateTime.UnixEpoch).TotalSeconds;
                RefreshRemaining();
                if (RemainingSeconds <= 0) Finish();
            }
            Changed?.Invoke();
        }

        private void Update()
        {
            if (!IsRunning || Time.unscaledTime < nextTick) return;
            nextTick = Time.unscaledTime + 0.2f;
            RefreshRemaining();
            if (RemainingSeconds <= 0) Finish();
            else Changed?.Invoke();
        }

        private void ResumeInternal()
        {
            IsRunning = true;
            endUtcSeconds = DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalSeconds + RemainingSeconds;
            Persist(); Changed?.Invoke();
        }

        private void RefreshRemaining()
        {
            if (!IsRunning) return;
            var now = DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalSeconds;
            RemainingSeconds = Mathf.Max(0, Mathf.CeilToInt((float)(endUtcSeconds - now)));
        }

        private void Finish()
        {
            var completedMode = Mode;
            IsRunning = false;
            Mode = TimerMode.Idle;
            RemainingSeconds = 0;
            if (completedMode == TimerMode.Focus)
            {
                var minutes = Mathf.Max(1, Mathf.RoundToInt(DurationSeconds / 60f));
                ProgressionManager.Instance.CompleteFocus(minutes);
                DialogueManager.Instance.Say("FocusCompleted");
                NotificationManager.Instance.Show("Focus complete", "You showed up. That counts.");
                AudioManager.Instance.PlayCompletion();
            }
            else DialogueManager.Instance.Say("BreakCompleted");
            Persist(); Changed?.Invoke(); Completed?.Invoke();
        }

        private void Persist()
        {
            var data = SaveManager.Instance.Data;
            data.timerMode = Mode.ToString();
            data.timerRunning = IsRunning;
            data.timerDurationSeconds = DurationSeconds;
            data.timerRemainingSeconds = RemainingSeconds;
            data.timerEndUtcTicks = IsRunning ? DateTime.UnixEpoch.AddSeconds(endUtcSeconds).Ticks : 0;
            SaveManager.Instance.Save();
        }
    }
}

