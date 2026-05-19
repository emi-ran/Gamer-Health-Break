using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Controls;
using System.Windows.Threading;

namespace twenty.Presentation
{
    public partial class OverlayWindow : Window
    {
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int WS_EX_LAYERED = 0x80000;

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        private readonly DispatcherTimer _mouseCheckTimer;
        private bool _isMouseOver;
        private bool _isFadedIn;

        public OverlayWindow()
        {
            InitializeComponent();
            PositionWindow();

            _isFadedIn = true; // Starts at 0.85 opacity

            _mouseCheckTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _mouseCheckTimer.Tick += OnMouseCheckTick;
            _mouseCheckTimer.Start();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            // Make window click-through using Win32 API
            var helper = new WindowInteropHelper(this);
            IntPtr hwnd = helper.Handle;
            int extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle | WS_EX_TRANSPARENT | WS_EX_LAYERED);
        }

        private void PositionWindow()
        {
            double workAreaWidth = SystemParameters.WorkArea.Width;
            this.Left = workAreaWidth - this.Width - 15;
            this.Top = 15;
        }

        public void Update(string time, string status, string prompt, bool isRed)
        {
            TimeText.Text = time;
            StatusText.Text = status;

            if (string.IsNullOrEmpty(prompt))
            {
                PromptText.Visibility = Visibility.Collapsed;
                DividerBorder.Visibility = Visibility.Collapsed;
                this.Width = 110;
                this.Height = 55;
            }
            else
            {
                PromptText.Text = prompt;
                PromptText.Visibility = Visibility.Visible;
                DividerBorder.Visibility = Visibility.Visible;
                this.Width = 280;
                this.Height = 70;
            }

            PositionWindow();

            if (isRed)
            {
                var redBrush = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#EF4444"));
                TimeText.Foreground = redBrush;
                StatusText.Foreground = redBrush;
                MainBorder.BorderBrush = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#80EF4444"));
                MainShadow.Color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#EF4444");
            }
            else
            {
                TimeText.Foreground = System.Windows.Media.Brushes.White;
                StatusText.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#80FFFFFF"));
                MainBorder.BorderBrush = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#8000F0FF"));
                MainShadow.Color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#00F0FF");
            }
        }

        private void OnMouseCheckTick(object? sender, EventArgs e)
        {
            var mousePos = System.Windows.Forms.Cursor.Position;

            double scale = VisualTreeHelper.GetDpi(this).DpiScaleX;
            double overlayLeft = this.Left * scale;
            double overlayTop = this.Top * scale;
            double overlayWidth = this.Width * scale;
            double overlayHeight = this.Height * scale;

            double margin = 15 * scale;

            bool isCurrentlyOver = mousePos.X >= (overlayLeft - margin) &&
                                   mousePos.X <= (overlayLeft + overlayWidth + margin) &&
                                   mousePos.Y >= (overlayTop - margin) &&
                                   mousePos.Y <= (overlayTop + overlayHeight + margin);

            if (isCurrentlyOver != _isMouseOver)
            {
                _isMouseOver = isCurrentlyOver;
                if (_isMouseOver)
                {
                    FadeOut(); // Fade out when mouse is over
                }
                else
                {
                    FadeIn(); // Fade in when mouse is away
                }
            }
        }

        public void FadeIn()
        {
            if (_isFadedIn) return;
            _isFadedIn = true;

            var anim = new DoubleAnimation(0.85, TimeSpan.FromMilliseconds(200));
            MainGrid.BeginAnimation(Grid.OpacityProperty, anim);
        }

        public void FadeOut()
        {
            if (!_isFadedIn) return;
            _isFadedIn = false;

            var anim = new DoubleAnimation(0.05, TimeSpan.FromMilliseconds(250));
            MainGrid.BeginAnimation(Grid.OpacityProperty, anim);
        }

        protected override void OnClosed(EventArgs e)
        {
            _mouseCheckTimer.Stop();
            base.OnClosed(e);
        }
    }
}
