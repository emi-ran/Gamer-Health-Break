using System;
using System.Windows;
using System.Windows.Controls;
using twenty.Models;
using twenty.Services;
using Application = System.Windows.Application;
using ComboBox = System.Windows.Controls.ComboBox;
using ComboBoxItem = System.Windows.Controls.ComboBoxItem;

namespace twenty
{
    public partial class MainWindow : Window
    {
        private void LoadSettingsIntoUI()
        {
            _isSettingsLoading = true;

            // Load Play Duration
            double playMins = _settings.PlayDurationMinutes;
            bool playMatched = false;
            foreach (ComboBoxItem item in ComboPlayDuration.Items)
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
                foreach (ComboBoxItem item in ComboPlayDuration.Items)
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
            foreach (ComboBoxItem item in ComboBreakDuration.Items)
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
                foreach (ComboBoxItem item in ComboBreakDuration.Items)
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

            CheckOverlayEnabled.IsChecked = _settings.OverlayEnabled;
            SetComboBoxSelectedTag(ComboOverlayPosition, _settings.OverlayPosition);
            SetComboBoxSelectedTag(ComboSnoozeDuration, _settings.SnoozeDurationMinutes.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
            SetComboBoxSelectedTag(ComboMaxSnoozes, _settings.MaxSnoozes.ToString());
            CheckPrewarning.IsChecked = _settings.PrewarningEnabled;
            CheckSoundEnabled.IsChecked = _settings.SoundEnabled;
            CheckAutoStart.IsChecked = _settings.AutoStartWithWindows;
            SetComboBoxSelectedTag(ComboLocale, _settings.Locale);

            _isSettingsLoading = false;
        }

        private void SetComboBoxSelectedTag(ComboBox comboBox, string tagValue)
        {
            foreach (ComboBoxItem item in comboBox.Items)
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

        private void SettingsChanged(object sender, RoutedEventArgs e)
        {
            if (_isSettingsLoading) return;

            // Gather settings values from UI
            if (ComboPlayDuration.SelectedItem is ComboBoxItem playItem)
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

            _settings.OverlayEnabled = CheckOverlayEnabled.IsChecked ?? true;
            if (ComboOverlayPosition.SelectedItem is ComboBoxItem posItem && posItem.Tag != null)
            {
                _settings.OverlayPosition = posItem.Tag.ToString()!;
            }

            if (ComboSnoozeDuration.SelectedItem is ComboBoxItem snoozeItem && snoozeItem.Tag != null)
            {
                if (double.TryParse(snoozeItem.Tag.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double sMins))
                {
                    _settings.SnoozeDurationMinutes = sMins;
                }
            }

            if (ComboMaxSnoozes.SelectedItem is ComboBoxItem maxSnoozeItem && maxSnoozeItem.Tag != null)
            {
                if (int.TryParse(maxSnoozeItem.Tag.ToString(), out int maxS))
                {
                    _settings.MaxSnoozes = maxS;
                }
            }

            _settings.PrewarningEnabled = CheckPrewarning.IsChecked ?? true;
            _settings.SoundEnabled = CheckSoundEnabled.IsChecked ?? true;

            bool autoStart = CheckAutoStart.IsChecked ?? false;
            if (_settings.AutoStartWithWindows != autoStart)
            {
                _settings.AutoStartWithWindows = autoStart;
                AutoStartHelper.SetAutoStart(autoStart);
            }

            if (ComboLocale.SelectedItem is ComboBoxItem localeItem && localeItem.Tag != null)
            {
                _settings.Locale = localeItem.Tag.ToString()!;
            }

            // Save and sync settings
            SettingsManager.SaveSettings(_settings);
            _timer.UpdateSettings(_settings);
            
            LocaleHelper.SwitchLocale(_settings.Locale);
            UpdateUIStrings();
            if (Application.Current is App app)
            {
                app.UpdateTrayMenuLocale();
            }

            // Handle Overlay Visibility and Position changes
            if (!_settings.OverlayEnabled && _overlayWindow != null)
            {
                _overlayWindow.Hide();
            }
            else if (_settings.OverlayEnabled && _overlayWindow != null)
            {
                _overlayWindow.SetOverlayPosition(_settings.OverlayPosition);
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

        private void CustomPlayDuration_TextChanged(object sender, TextChangedEventArgs? e)
        {
            if (_isSettingsLoading) return;
            if (PanelCustomPlay == null || !PanelCustomPlay.IsVisible) return;

            double.TryParse(TxtCustomPlayMin.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double mins);
            double.TryParse(TxtCustomPlaySec.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double secs);

            double totalMins = mins + (secs / 60.0);
            if (totalMins > 0)
            {
                _settings.PlayDurationMinutes = totalMins;
                SettingsManager.SaveSettings(_settings);
                _timer.UpdateSettings(_settings);
                UpdateTickDisplay(_timer.TimeLeft, _timer.TotalPhaseSeconds);
            }
        }

        private void CustomBreakDuration_TextChanged(object sender, TextChangedEventArgs? e)
        {
            if (_isSettingsLoading) return;
            if (PanelCustomBreak == null || !PanelCustomBreak.IsVisible) return;

            int.TryParse(TxtCustomBreakMin.Text, out int mins);
            int.TryParse(TxtCustomBreakSec.Text, out int secs);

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
