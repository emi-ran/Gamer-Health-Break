using System;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using twenty.Services;
using Application = System.Windows.Application;
using MessageBox = System.Windows.MessageBox;

namespace twenty
{
    public partial class App : Application
    {
        private static Mutex? _mutex;
        private NotifyIcon? _notifyIcon;
        private MainWindow? _mainWindow;
        private ToolStripMenuItem? _showItem;
        private ToolStripMenuItem? _playPauseItem;
        private ToolStripMenuItem? _snoozeItem;
        private ToolStripMenuItem? _breakNowItem;
        private ToolStripMenuItem? _exitItem;

        protected override void OnStartup(StartupEventArgs e)
        {
            // 1. Single Instance Check
            _mutex = new Mutex(true, "Global\\twenty_GamerBreakReminder", out bool createdNew);
            if (!createdNew)
            {
                MessageBox.Show("Game Break Reminder is already running.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                Shutdown();
                return;
            }

            base.OnStartup(e);

            // 2. Initialize Main Window
            _mainWindow = new MainWindow();
            _mainWindow.Show();

            // 3. Initialize System Tray Icon
            SetupTrayIcon();
        }

        private void SetupTrayIcon()
        {
            _notifyIcon = new NotifyIcon();
            
            try
            {
                string? exePath = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exePath) && exePath.EndsWith(".dll"))
                {
                    string possibleExe = exePath.Substring(0, exePath.Length - 4) + ".exe";
                    if (System.IO.File.Exists(possibleExe))
                    {
                        exePath = possibleExe;
                    }
                }
                
                Icon? icon = null;
                if (!string.IsNullOrEmpty(exePath))
                {
                    icon = Icon.ExtractAssociatedIcon(exePath);
                }
                _notifyIcon.Icon = icon ?? SystemIcons.Application;
            }
            catch
            {
                _notifyIcon.Icon = SystemIcons.Application;
            }

            _showItem = new ToolStripMenuItem("Show Dashboard", null, (s, e) => ShowMainWindow());
            _playPauseItem = new ToolStripMenuItem("Start / Resume", null, (s, e) => _mainWindow?.TogglePlayPause());
            _snoozeItem = new ToolStripMenuItem("Snooze", null, (s, e) => _mainWindow?.TriggerSnooze());
            _breakNowItem = new ToolStripMenuItem("Break Now", null, (s, e) => _mainWindow?.TriggerBreakNow());
            _exitItem = new ToolStripMenuItem("Exit", null, (s, e) => ExitApplication());

            // Context Menu
            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add(_showItem);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add(_playPauseItem);
            contextMenu.Items.Add(_snoozeItem);
            contextMenu.Items.Add(_breakNowItem);
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add(_exitItem);
            
            _notifyIcon.ContextMenuStrip = contextMenu;
            _notifyIcon.Visible = true;

            UpdateTrayMenuLocale();

            // Double Click Restore
            _notifyIcon.DoubleClick += (s, e) => ShowMainWindow();
        }

        public void UpdateTrayMenuLocale()
        {
            if (_showItem != null)
            {
                string t = LocaleHelper.GetString("tray_show");
                _showItem.Text = !string.IsNullOrEmpty(t) ? t : "Show Dashboard";
            }
            if (_playPauseItem != null)
            {
                bool active = _mainWindow?.Timer.TimerActive ?? false;
                string key = active ? "tray_pause" : "tray_play";
                string t = LocaleHelper.GetString(key);
                _playPauseItem.Text = !string.IsNullOrEmpty(t) ? t : (active ? "Pause" : "Start / Resume");
            }
            if (_snoozeItem != null)
            {
                string t = LocaleHelper.GetString("tray_snooze");
                _snoozeItem.Text = !string.IsNullOrEmpty(t) ? t : "Snooze";
            }
            if (_breakNowItem != null)
            {
                string t = LocaleHelper.GetString("tray_break_now");
                _breakNowItem.Text = !string.IsNullOrEmpty(t) ? t : "Break Now";
            }
            if (_exitItem != null)
            {
                string t = LocaleHelper.GetString("tray_exit");
                _exitItem.Text = !string.IsNullOrEmpty(t) ? t : "Exit";
            }
        }

        public void UpdateTrayTooltip(string timeStr, string statusText)
        {
            if (_notifyIcon == null) return;

            string title = LocaleHelper.GetString("app_title");
            if (string.IsNullOrEmpty(title)) title = "Gamer Health Break";

            string tooltip = $"{title}: {timeStr} ({statusText})";
            if (tooltip.Length > 63)
            {
                tooltip = tooltip.Substring(0, 63);
            }

            _notifyIcon.Text = tooltip;

            // Also refresh play/pause item text if needed
            if (_playPauseItem != null)
            {
                bool active = _mainWindow?.Timer.TimerActive ?? false;
                string key = active ? "tray_pause" : "tray_play";
                string t = LocaleHelper.GetString(key);
                _playPauseItem.Text = !string.IsNullOrEmpty(t) ? t : (active ? "Pause" : "Start / Resume");
            }
        }

        public void ShowNotification(string title, string text)
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.ShowBalloonTip(3000, title, text, ToolTipIcon.Info);
            }
        }

        private void ShowMainWindow()
        {
            if (_mainWindow != null)
            {
                _mainWindow.Show();
                if (_mainWindow.WindowState == WindowState.Minimized)
                {
                    _mainWindow.WindowState = WindowState.Normal;
                }
                _mainWindow.Activate();
            }
        }

        private void ExitApplication()
        {
            SoundService.StopRepeating();
            Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }

            if (_mutex != null)
            {
                _mutex.ReleaseMutex();
                _mutex.Dispose();
            }

            base.OnExit(e);
        }
    }
}
