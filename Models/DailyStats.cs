using System;

namespace twenty.Models
{
    public class DailyStats
    {
        public string DateString { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");
        public int CompletedBreaks { get; set; } = 0;
        public int SnoozedBreaks { get; set; } = 0;
        public int TotalFocusedSeconds { get; set; } = 0;
    }
}
