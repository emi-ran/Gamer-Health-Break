using System;

namespace twenty.Models
{
    public class AppSettings
    {
        public double PlayDurationMinutes { get; set; } = 30.0;
        public int BreakDurationSeconds { get; set; } = 60;
        public bool SoundEnabled { get; set; } = true;
        public bool PrewarningEnabled { get; set; } = true;
        public bool OverlayEnabled { get; set; } = true;
        public string OverlayPosition { get; set; } = "TopRight"; // TopRight, TopLeft, BottomRight, BottomLeft
        public string Locale { get; set; } = "en";
        public double SnoozeDurationMinutes { get; set; } = 5.0;
        public int MaxSnoozes { get; set; } = 3;
        public bool AutoStartWithWindows { get; set; } = false;
        public bool FirstTimeCloseWarningShown { get; set; } = false;
    }
}

