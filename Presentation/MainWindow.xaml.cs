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
            "prompt_eye",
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
        private string _currentPromptKey = "prompt_eye";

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

        private void LoadSettingsIntoUI()
        {
            _isSettingsLoading = true;

            // Load Play Duration
            double playMins = _settings.PlayDurationMinutes;
            bool playMatched = false;
            foreach (System.Windows.Controls.ComboBoxItem item in ComboPlayDuration.Items)
            {
                if (item.Tag?.ToString() != "custom" && 
                    double.TryParse(item.Tag?.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double val) &&
                    Math.Abs(val - playMins) < 0.0001)
                {
                    ComboPlayDuration.SelectedItem = item;
                    ComboPlayDuration.Visibility = Visibility.Visible;
                    PanelCustomPlay.Visibility = Visibility.Collapsed;
                    playMatched = true;
                    break;
                }
            }

            if (!playMatched)
            {
                // Select custom
                foreach (System.Windows.Controls.ComboBoxItem item in ComboPlayDuration.Items)
                {
                    if (item.Tag?.ToString() == "custom")
                    {
                        ComboPlayDuration.SelectedItem = item;
                        ComboPlayDuration.Visibility = Visibility.Collapsed;
                        PanelCustomPlay.Visibility = Visibility.Visible;
                        int m = (int)playMins;
                        int s = (int)Math.Round((playMins - m) * 60);
                        TxtCustomPlayMin.Text = m.ToString();
                        TxtCustomPlaySec.Text = s.ToString();
                        break;
                    }
                }
            }

            // Load Break Duration
            int breakSecs = _settings.BreakDurationSeconds;
            bool breakMatched = false;
            foreach (System.Windows.Controls.ComboBoxItem item in ComboBreakDuration.Items)
            {
                if (item.Tag?.ToString() != "custom" && 
                    int.TryParse(item.Tag?.ToString(), out int val) &&
                    val == breakSecs)
                {
                    ComboBreakDuration.SelectedItem = item;
                    ComboBreakDuration.Visibility = Visibility.Visible;
                    PanelCustomBreak.Visibility = Visibility.Collapsed;
                    breakMatched = true;
                    break;
                }
            }

            if (!breakMatched)
            {
                foreach (System.Windows.Controls.ComboBoxItem item in ComboBreakDuration.Items)
                {
                    if (item.Tag?.ToString() == "custom")
                    {
                        ComboBreakDuration.SelectedItem = item;
                        ComboBreakDuration.Visibility = Visibility.Collapsed;
                        PanelCustomBreak.Visibility = Visibility.Visible;
                        TxtCustomBreakMin.Text = (breakSecs / 60).ToString();
                        TxtCustomBreakSec.Text = (breakSecs % 60).ToString();
                        break;
                    }
                }
            }

            SetComboBoxSelectedTag(ComboLocale, _settings.Locale);
            CheckPrewarning.IsChecked = _settings.PrewarningEnabled;
            CheckSoundEnabled.IsChecked = _settings.SoundEnabled;

            _isSettingsLoading = false;
        }

        private void SetComboBoxSelectedTag(System.Windows.Controls.ComboBox comboBox, string tagValue)
        {
            foreach (System.Windows.Controls.ComboBoxItem item in comboBox.Items)
            {
                if (item.Tag?.ToString() == tagValue || 
                    (tagValue.StartsWith("0.166") && item.Tag?.ToString() == "0.1667") ||
                    (tagValue.StartsWith("1.166") && item.Tag?.ToString() == "1.1667"))
                {
                    comboBox.SelectedItem = item;
                    break;
                }
            }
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

        // Custom Window Actions
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.Hide(); // Hide to system tray instead of taskbar minimize
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Hide(); // Hide to tray on click of close button
        }

        // Action Button click handlers
        private void BtnPlayPause_Click(object sender, RoutedEventArgs e)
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
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            _timer.Reset();
            GamerToast.Visibility = Visibility.Collapsed;
            UpdateControlButtons(_timer.CurrentMode);
        }

        private void BtnBreakNow_Click(object sender, RoutedEventArgs e)
        {
            _timer.StartBreak();
            GamerToast.Visibility = Visibility.Collapsed;
        }

        private void BtnSkip_Click(object sender, RoutedEventArgs e)
        {
            _timer.SkipBreak();
        }

        private void BtnDone_Click(object sender, RoutedEventArgs e)
        {
            _timer.DoneBreak();
        }

        private void BtnStartBreak_Click(object sender, RoutedEventArgs e)
        {
            _timer.StartBreak();
            GamerToast.Visibility = Visibility.Collapsed;
        }

        private void BtnSnooze_Click(object sender, RoutedEventArgs e)
        {
            _timer.Snooze();
            GamerToast.Visibility = Visibility.Collapsed;
        }

        // Settings view navigation
        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            DashboardView.Visibility = Visibility.Collapsed;
            SettingsView.Visibility = Visibility.Visible;
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            SettingsView.Visibility = Visibility.Collapsed;
            DashboardView.Visibility = Visibility.Visible;
        }

        // Settings modification listener
        private void SettingsChanged(object sender, RoutedEventArgs e)
        {
            if (_isSettingsLoading) return;

            // Gather settings values from UI
            if (ComboPlayDuration.SelectedItem is System.Windows.Controls.ComboBoxItem playItem)
            {
                string tagVal = playItem.Tag?.ToString() ?? string.Empty;
                if (tagVal == "custom")
                {
                    ComboPlayDuration.Visibility = Visibility.Collapsed;
                    PanelCustomPlay.Visibility = Visibility.Visible;
                    CustomPlayDuration_TextChanged(null!, null!);
                }
                else
                {
                    ComboPlayDuration.Visibility = Visibility.Visible;
                    PanelCustomPlay.Visibility = Visibility.Collapsed;
                    if (double.TryParse(tagVal, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double playMins))
                    {
                        _settings.PlayDurationMinutes = playMins;
                    }
                }
            }

            if (ComboBreakDuration.SelectedItem is ComboBoxItem breakItem)
            {
                string tagVal = breakItem.Tag?.ToString() ?? string.Empty;
                if (tagVal == "custom")
                {
                    ComboBreakDuration.Visibility = Visibility.Collapsed;
                    PanelCustomBreak.Visibility = Visibility.Visible;
                    CustomBreakDuration_TextChanged(null!, null!);
                }
                else
                {
                    ComboBreakDuration.Visibility = Visibility.Visible;
                    PanelCustomBreak.Visibility = Visibility.Collapsed;
                    if (int.TryParse(tagVal, out int breakSecs))
                    {
                        _settings.BreakDurationSeconds = breakSecs;
                    }
                }
            }

            if (ComboLocale.SelectedItem is ComboBoxItem localeItem && localeItem.Tag != null)
            {
                _settings.Locale = localeItem.Tag.ToString()!;
            }

            _settings.PrewarningEnabled = CheckPrewarning.IsChecked ?? true;
            _settings.SoundEnabled = CheckSoundEnabled.IsChecked ?? true;

            // Save and sync settings
            SettingsManager.SaveSettings(_settings);
            _timer.UpdateSettings(_settings);
            
            LocaleHelper.SwitchLocale(_settings.Locale);
            UpdateUIStrings();
            if (System.Windows.Application.Current is App app)
            {
                app.UpdateTrayMenuLocale();
            }
            UpdateTickDisplay(_timer.TimeLeft, _timer.TotalPhaseSeconds);
        }

        private void BtnCancelCustomPlay_Click(object sender, RoutedEventArgs e)
        {
            _isSettingsLoading = true;
            ComboPlayDuration.SelectedIndex = 0; // Default to 20 Min
            PanelCustomPlay.Visibility = Visibility.Collapsed;
            ComboPlayDuration.Visibility = Visibility.Visible;
            _isSettingsLoading = false;
            SettingsChanged(null!, null!);
        }

        private void BtnCancelCustomBreak_Click(object sender, RoutedEventArgs e)
        {
            _isSettingsLoading = true;
            ComboBreakDuration.SelectedIndex = 0; // Default to 20 Sec
            PanelCustomBreak.Visibility = Visibility.Collapsed;
            ComboBreakDuration.Visibility = Visibility.Visible;
            _isSettingsLoading = false;
            SettingsChanged(null!, null!);
        }

        private void CustomPlayDuration_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs? e)
        {
            if (_isSettingsLoading) return;
            if (PanelCustomPlay == null || !PanelCustomPlay.IsVisible) return;

            double mins = 0;
            double secs = 0;

            double.TryParse(TxtCustomPlayMin.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out mins);
            double.TryParse(TxtCustomPlaySec.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out secs);

            double totalMins = mins + (secs / 60.0);
            if (totalMins > 0)
            {
                _settings.PlayDurationMinutes = totalMins;
                SettingsManager.SaveSettings(_settings);
                _timer.UpdateSettings(_settings);
                UpdateTickDisplay(_timer.TimeLeft, _timer.TotalPhaseSeconds);
            }
        }

        private void CustomBreakDuration_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs? e)
        {
            if (_isSettingsLoading) return;
            if (PanelCustomBreak == null || !PanelCustomBreak.IsVisible) return;

            int mins = 0;
            int secs = 0;

            int.TryParse(TxtCustomBreakMin.Text, out mins);
            int.TryParse(TxtCustomBreakSec.Text, out secs);

            int totalSecs = (mins * 60) + secs;
            if (totalSecs > 0)
            {
                _settings.BreakDurationSeconds = totalSecs;
                SettingsManager.SaveSettings(_settings);
                _timer.UpdateSettings(_settings);
                UpdateTickDisplay(_timer.TimeLeft, _timer.TotalPhaseSeconds);
            }
        }
    }
}
