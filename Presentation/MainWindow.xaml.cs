using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using twenty.Models;
using twenty.Services;
using Application = System.Windows.Application;

namespace twenty
{
    public partial class MainWindow : Window
    {
        private AppSettings _settings;
        private readonly TimerEngine _timer;
        private readonly StatsService _statsService;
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

        public TimerEngine Timer => _timer;

        public MainWindow()
        {
            InitializeComponent();

            // Load settings
            _settings = SettingsManager.LoadSettings();

            // Initialize stats service
            _statsService = new StatsService();
            _statsService.StatsUpdated += OnStatsUpdated;

            // Initialize timer engine
            _timer = new TimerEngine(_settings);
            _timer.Tick += OnTimerTick;
            _timer.StateChanged += OnTimerStateChanged;
            _timer.BreakDue += OnTimerBreakDue;
            _timer.BreakCompleted += OnBreakCompleted;
            _timer.BreakSnoozed += OnBreakSnoozed;
            _timer.FocusSecondElapsed += OnFocusSecondElapsed;

            // Load UI strings & selections
            LoadSettingsIntoUI();
            LocaleHelper.SwitchLocale(_settings.Locale);
            UpdateUIStrings();

            // Initialize tick & stats display
            UpdateTickDisplay(_timer.TimeLeft, _timer.TotalPhaseSeconds);
            UpdateTimerStatusText(_timer.CurrentMode);
            UpdateStatsDisplay(_statsService.CurrentStats);

            _isSettingsLoading = false;
        }

        private void OnStatsUpdated(DailyStats stats)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateStatsDisplay(stats);
            });
        }

        private void UpdateStatsDisplay(DailyStats stats)
        {
            TxtStatBreaks.Text = stats.CompletedBreaks.ToString();
            TxtStatSnoozes.Text = stats.SnoozedBreaks.ToString();

            int totalMinutes = stats.TotalFocusedSeconds / 60;
            if (totalMinutes < 60)
            {
                TxtStatFocusTime.Text = $"{totalMinutes}m";
            }
            else
            {
                int hours = totalMinutes / 60;
                int mins = totalMinutes % 60;
                TxtStatFocusTime.Text = $"{hours}h {mins}m";
            }
        }

        private void OnBreakCompleted()
        {
            _statsService.RecordBreakCompleted();
        }

        private void OnBreakSnoozed()
        {
            _statsService.RecordBreakSnoozed();
        }

        private void OnFocusSecondElapsed(int seconds)
        {
            _statsService.AddFocusedSeconds(seconds);
        }

        private void UpdateUIStrings()
        {
            UpdateTimerStatusText(_timer.CurrentMode);
            if (BreakPromptBorder.Visibility == Visibility.Visible)
            {
                BreakPromptText.Text = $"{LocaleHelper.GetString("label_additional_tip")} {LocaleHelper.GetString(_currentPromptKey)}";
            }
            UpdateStatsDisplay(_statsService.CurrentStats);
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

            // Update System Tray Tooltip
            if (Application.Current is App app)
            {
                string statusText = LocaleHelper.GetString(GetStatusLocaleKey(_timer.CurrentMode));
                app.UpdateTrayTooltip(timeStr, statusText);
            }

            // Update Progress Ring (circumference for radius 85 is ~534.07)
            double circumference = 534.07;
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

            bool shouldShowOverlay = _settings.OverlayEnabled && (isLast10Secs || isWaitingForAction || isBreakMode);

            if (shouldShowOverlay)
            {
                if (_overlayWindow == null)
                {
                    _overlayWindow = new Presentation.OverlayWindow();
                }

                string statusStr = isBreakMode ? LocaleHelper.GetString("status_break") : 
                                   (isWaitingForAction ? LocaleHelper.GetString("toast_title") : LocaleHelper.GetString("status_play"));
                string promptStr = isBreakMode ? $"{LocaleHelper.GetString("main_prompt")} | {LocaleHelper.GetString(_currentPromptKey)}" : string.Empty;
                bool isRed = isWaitingForAction;

                _overlayWindow.Update(timeStr, statusStr, promptStr, isRed, _settings.OverlayPosition);
                
                if (_overlayWindow.Visibility != Visibility.Visible)
                {
                    _overlayWindow.Show();
                }
            }
            else
            {
                if (_overlayWindow != null && _overlayWindow.Visibility == Visibility.Visible)
                {
                    _overlayWindow.Hide();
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
                var app = Application.Current as App;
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

        public void TogglePlayPause()
        {
            Dispatcher.Invoke(() =>
            {
                if (_timer.TimerActive)
                {
                    _timer.Pause();
                }
                else
                {
                    _timer.Start();
                }
                UpdateControlButtons(_timer.CurrentMode);
            });
        }

        public void TriggerSnooze()
        {
            Dispatcher.Invoke(() =>
            {
                _timer.Snooze();
                GamerToast.Visibility = Visibility.Collapsed;
            });
        }

        public void TriggerBreakNow()
        {
            Dispatcher.Invoke(() =>
            {
                _timer.StartBreak();
                GamerToast.Visibility = Visibility.Collapsed;
            });
        }

        protected override void OnClosed(EventArgs e)
        {
            if (_overlayWindow != null)
            {
                _overlayWindow.Close();
                _overlayWindow = null;
            }
            base.OnClosed(e);
        }
    }
}
