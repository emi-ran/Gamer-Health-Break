using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Controls;
using System.Windows.Threading;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using Brushes = System.Windows.Media.Brushes;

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
        private bool _isFadedIn = true;
        private string _overlayPosition = "TopRight";

        public OverlayWindow()
        {
            InitializeComponent();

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

            PositionWindow();
        }

        public void SetOverlayPosition(string position)
        {
            _overlayPosition = position;
            PositionWindow();
        }

        private void PositionWindow()
        {
            double workAreaWidth = SystemParameters.WorkArea.Width;
            double workAreaHeight = SystemParameters.WorkArea.Height;
            double margin = 16;

            switch (_overlayPosition)
            {
                case "TopLeft":
                    this.Left = margin;
                    this.Top = margin;
                    break;
                case "BottomLeft":
                    this.Left = margin;
                    this.Top = Math.Max(0, workAreaHeight - this.Height - margin);
                    break;
                case "BottomRight":
                    this.Left = Math.Max(0, workAreaWidth - this.Width - margin);
                    this.Top = Math.Max(0, workAreaHeight - this.Height - margin);
                    break;
                case "TopRight":
                default:
                    this.Left = Math.Max(0, workAreaWidth - this.Width - margin);
                    this.Top = margin;
                    break;
            }
        }

        public void Update(string time, string status, string prompt, bool isRed, string position)
        {
            _overlayPosition = position;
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
                var redBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
                TimeText.Foreground = redBrush;
                StatusText.Foreground = redBrush;
                MainBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#80EF4444"));
                MainShadow.Color = (Color)ColorConverter.ConvertFromString("#EF4444");
            }
            else
            {
                TimeText.Foreground = Brushes.White;
                StatusText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#80FFFFFF"));
                MainBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8000F0FF"));
                MainShadow.Color = (Color)ColorConverter.ConvertFromString("#00F0FF");
            }
        }

        private void OnMouseCheckTick(object? sender, EventArgs e)
        {
            if (this.Visibility != Visibility.Visible) return;

            var mousePos = System.Windows.Forms.Cursor.Position;

            var source = PresentationSource.FromVisual(this);
            double scale = source?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;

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
                    FadeOut();
                }
                else
                {
                    FadeIn();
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
