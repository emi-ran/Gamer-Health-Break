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
                // Extract icon directly from the compiled executable
                string? exePath = Environment.ProcessPath;
                // Assembly location might be dll in .NET Core/10, check for .exe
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
            _exitItem = new ToolStripMenuItem("Exit", null, (s, e) => ExitApplication());

            // Context Menu
            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add(_showItem);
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
                _showItem.Text = Services.LocaleHelper.GetString("tray_show") is var showText && !string.IsNullOrEmpty(showText) ? showText : "Show Dashboard";
            }
            if (_exitItem != null)
            {
                _exitItem.Text = Services.LocaleHelper.GetString("tray_exit") is var exitText && !string.IsNullOrEmpty(exitText) ? exitText : "Exit";
            }
            if (_notifyIcon != null)
            {
                _notifyIcon.Text = Services.LocaleHelper.GetString("app_title") is var titleText && !string.IsNullOrEmpty(titleText) ? titleText : "Gamer Health Break";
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
