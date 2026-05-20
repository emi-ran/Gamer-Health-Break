using System.Windows;
using System.Windows.Input;
using twenty.Services;

namespace twenty
{
    public partial class MainWindow : Window
    {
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
            if (!_settings.FirstTimeCloseWarningShown)
            {
                string title = LocaleHelper.GetString("close_warning_title");
                string msg = LocaleHelper.GetString("close_warning_message");
                System.Windows.MessageBox.Show(this, msg, title, MessageBoxButton.OK, MessageBoxImage.Information);
                _settings.FirstTimeCloseWarningShown = true;
                SettingsManager.SaveSettings(_settings);
            }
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
    }
}
