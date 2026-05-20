using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using twenty.Models;
using twenty.Services;

namespace twenty
{
    public partial class MainWindow : Window
    {
        private AppSettings _settings;
        private readonly TimerEngine _timer;
        private Presentation.OverlayWindow? _overlayWindow;
        private bool _isSettingsLoading = true;

        private readonly string[] _prompts = new[]
        {
            "prompt_posture",
            "prompt_wrist",
            "prompt_hydration",
            "prompt_neck",
            "prompt_shoulders",
            "prompt_back",
            "prompt_fingers",
            "prompt_breath",
            "prompt_walk",
            "prompt_stand",
            "prompt_ankles"
        };
        private string _currentPromptKey = "prompt_posture";

        public MainWindow()
        {
            InitializeComponent();

            // Load settings
            _settings = SettingsManager.LoadSettings();

            // Initialize timer engine
            _timer = new TimerEngine(_settings);
            _timer.Tick += OnTimerTick;
            _timer.StateChanged += OnTimerStateChanged;
            _timer.BreakDue += OnTimerBreakDue;

            // Load UI strings & selections
            LoadSettingsIntoUI();
            LocaleHelper.SwitchLocale(_settings.Locale);
            UpdateUIStrings();

            // Initialize tick display
            UpdateTickDisplay(_timer.TimeLeft, _timer.TotalPhaseSeconds);
            UpdateTimerStatusText(_timer.CurrentMode);

            _isSettingsLoading = false;
        }
        private void UpdateUIStrings()
        {
            // Force WPF to reload bound dynamic resource translations
            // In our case we load merged dictionary, so we just trigger status text refresh
            UpdateTimerStatusText(_timer.CurrentMode);
            if (BreakPromptBorder.Visibility == Visibility.Visible)
            {
                BreakPromptText.Text = $"{LocaleHelper.GetString("label_additional_tip")} {LocaleHelper.GetString(_currentPromptKey)}";
            }
        }

        private void OnTimerTick(int timeLeft, int totalPhaseSeconds)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateTickDisplay(timeLeft, totalPhaseSeconds);
            });
        }

        private void UpdateTickDisplay(int timeLeft, int totalPhaseSeconds)
        {
            // Update Clock Text
            int mins = timeLeft / 60;
            int secs = timeLeft % 60;
            string timeStr = $"{mins:D2}:{secs:D2}";
            TimeDisplay.Text = timeStr;

            // Update Progress Ring
            double circumference = 565.4;
            double progressRatio = totalPhaseSeconds > 0 ? (double)timeLeft / totalPhaseSeconds : 0;
            ProgressRing.StrokeDashOffset = circumference - (circumference * progressRatio);

            // Update Pre-warning Banner (Visible in Play mode, last 60 seconds)
            if (_settings.PrewarningEnabled && _timer.CurrentMode == TimerMode.Play && timeLeft <= 60 && timeLeft > 0)
            {
                PrewarningBanner.Visibility = Visibility.Visible;
            }
            else
            {
                PrewarningBanner.Visibility = Visibility.Collapsed;
            }

            // Determine if overlay should be shown
            bool isLast10Secs = (_timer.CurrentMode == TimerMode.Play || _timer.CurrentMode == TimerMode.Snoozed) && timeLeft <= 10 && timeLeft > 0;
            bool isWaitingForAction = (_timer.CurrentMode == TimerMode.Play || _timer.CurrentMode == TimerMode.Snoozed) && timeLeft == 0 && !_timer.TimerActive;
            bool isBreakMode = _timer.CurrentMode == TimerMode.Break;

            if (isLast10Secs || isWaitingForAction || isBreakMode)
            {
                if (_overlayWindow == null)
                {
                    _overlayWindow = new Presentation.OverlayWindow();
                    _overlayWindow.Show();
                }

                string statusStr = isBreakMode ? LocaleHelper.GetString("status_break") : 
                                   (isWaitingForAction ? LocaleHelper.GetString("toast_title") : LocaleHelper.GetString("status_play"));
                string promptStr = isBreakMode ? $"{LocaleHelper.GetString("main_prompt")} | {LocaleHelper.GetString(_currentPromptKey)}" : string.Empty;
                bool isRed = isWaitingForAction;

                _overlayWindow.Update(timeStr, statusStr, promptStr, isRed);
            }
            else
            {
                if (_overlayWindow != null)
                {
                    _overlayWindow.Close();
                    _overlayWindow = null;
                }
            }
        }

        private void OnTimerStateChanged(TimerMode mode)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateTimerStatusText(mode);
                UpdateControlButtons(mode);

                // Handle Overlay & sound triggers based on state
                if (mode == TimerMode.Break)
                {
                    // Pick a random health prompt
                    var rand = new Random();
                    _currentPromptKey = _prompts[rand.Next(_prompts.Length)];
                    
                    BreakPromptBorder.Visibility = Visibility.Visible;
                    BreakPromptText.Text = $"{LocaleHelper.GetString("label_additional_tip")} {LocaleHelper.GetString(_currentPromptKey)}";

                }
                else
                {
                    BreakPromptBorder.Visibility = Visibility.Collapsed;
                }

                // Sync tick display immediately to update/show/hide overlay window
                UpdateTickDisplay(_timer.TimeLeft, _timer.TotalPhaseSeconds);
            });
        }

        private void OnTimerBreakDue()
        {
            Dispatcher.Invoke(() =>
            {
                // Play warning sound once
                if (_settings.SoundEnabled)
                {
                    SoundService.PlayChime();
                }

                // Show Local popup toast inside window
                GamerToast.Visibility = Visibility.Visible;

                // Send native OS notification (Balloon Tip)
                var app = System.Windows.Application.Current as App;
                app?.ShowNotification(
                    LocaleHelper.GetString("toast_title"),
                    LocaleHelper.GetString("toast_desc")
                );
            });
        }

        private void UpdateTimerStatusText(TimerMode mode)
        {
            StatusDisplay.Text = LocaleHelper.GetString(GetStatusLocaleKey(mode));
            UpdateTimerColors(mode);
        }

        private void UpdateTimerColors(TimerMode mode)
        {
            if (ProgressRing == null || StatusDisplay == null || TimeDisplay == null) return;

            string ringColorHex;
            string statusColorHex;
            string timeColorHex = "#FFFFFF";

            switch (mode)
            {
                case TimerMode.Play:
                    ringColorHex = "#00F0FF";  // Cyan
                    statusColorHex = "#00F0FF";
                    timeColorHex = "#FFFFFF";
                    break;
                case TimerMode.Break:
                    ringColorHex = "#10B981";  // Emerald Green
                    statusColorHex = "#10B981";
                    timeColorHex = "#FFFFFF";
                    break;
                case TimerMode.Paused:
                    ringColorHex = "#FBBF24";  // Amber Yellow
                    statusColorHex = "#FBBF24";
                    timeColorHex = "#80FFFFFF";
                    break;
                case TimerMode.Snoozed:
                    ringColorHex = "#A78BFA";  // Lavender Purple
                    statusColorHex = "#A78BFA";
                    timeColorHex = "#FFFFFF";
                    break;
                default:
                    ringColorHex = "#FBBF24";
                    statusColorHex = "#FBBF24";
                    timeColorHex = "#80FFFFFF";
                    break;
            }

            try
            {
                var brushConverter = new System.Windows.Media.BrushConverter();
                
                var ringBrush = brushConverter.ConvertFromString(ringColorHex) as System.Windows.Media.Brush;
                if (ringBrush != null) ProgressRing.Stroke = ringBrush;

                var statusBrush = brushConverter.ConvertFromString(statusColorHex) as System.Windows.Media.Brush;
                if (statusBrush != null) StatusDisplay.Foreground = statusBrush;

                var timeBrush = brushConverter.ConvertFromString(timeColorHex) as System.Windows.Media.Brush;
                if (timeBrush != null) TimeDisplay.Foreground = timeBrush;
            }
            catch
            {
                // Fallback in case of conversion failure
            }
        }

        private string GetStatusLocaleKey(TimerMode mode)
        {
            return mode switch
            {
                TimerMode.Play => "status_play",
                TimerMode.Break => "status_break",
                TimerMode.Paused => "status_paused",
                TimerMode.Snoozed => "status_snoozed",
                _ => "status_paused"
            };
        }

        private void UpdateControlButtons(TimerMode mode)
        {
            if (mode == TimerMode.Break)
            {
                BtnPlayPause.Visibility = Visibility.Collapsed;
                BtnReset.Visibility = Visibility.Collapsed;
                BtnBreakNow.Visibility = Visibility.Collapsed;
                
                BtnDone.Visibility = Visibility.Visible;
            }
            else
            {
                BtnPlayPause.Visibility = Visibility.Visible;
                BtnReset.Visibility = Visibility.Visible;
                BtnBreakNow.Visibility = Visibility.Visible;

                BtnDone.Visibility = Visibility.Collapsed;

                BtnPlayPause.Content = _timer.TimerActive ? LocaleHelper.GetString("btn_pause") : 
                    (mode == TimerMode.Paused ? LocaleHelper.GetString("btn_start") : LocaleHelper.GetString("btn_resume"));
            }
        }
    }
}
