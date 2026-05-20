using System;
using System.Windows;
using System.Windows.Controls;
using twenty.Models;
using twenty.Services;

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
