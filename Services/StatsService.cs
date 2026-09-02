using System;
using System.IO;
using System.Text.Json;
using twenty.Models;

namespace twenty.Services
{
    public class StatsService
    {
        private static readonly string AppDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "twenty"
        );

        private static readonly string StatsFilePath = Path.Combine(AppDataFolder, "stats.json");
        private readonly object _lock = new();

        public DailyStats CurrentStats { get; private set; }
        public event Action<DailyStats>? StatsUpdated;

        public StatsService()
        {
            CurrentStats = LoadStats();
        }

        private DailyStats LoadStats()
        {
            try
            {
                if (File.Exists(StatsFilePath))
                {
                    string json = File.ReadAllText(StatsFilePath);
                    var stats = JsonSerializer.Deserialize<DailyStats>(json);
                    if (stats != null && stats.DateString == DateTime.Today.ToString("yyyy-MM-dd"))
                    {
                        return stats;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load stats: {ex.Message}");
            }

            return new DailyStats();
        }

        public void SaveStats()
        {
            lock (_lock)
            {
                try
                {
                    if (!Directory.Exists(AppDataFolder))
                    {
                        Directory.CreateDirectory(AppDataFolder);
                    }

                    string json = JsonSerializer.Serialize(CurrentStats, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(StatsFilePath, json);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to save stats: {ex.Message}");
                }
            }
        }

        public void EnsureToday()
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            if (CurrentStats.DateString != today)
            {
                CurrentStats = new DailyStats { DateString = today };
                SaveStats();
                StatsUpdated?.Invoke(CurrentStats);
            }
        }

        public void RecordBreakCompleted()
        {
            EnsureToday();
            CurrentStats.CompletedBreaks++;
            SaveStats();
            StatsUpdated?.Invoke(CurrentStats);
        }

        public void RecordBreakSnoozed()
        {
            EnsureToday();
            CurrentStats.SnoozedBreaks++;
            SaveStats();
            StatsUpdated?.Invoke(CurrentStats);
        }

        public void AddFocusedSeconds(int seconds)
        {
            EnsureToday();
            CurrentStats.TotalFocusedSeconds += seconds;
            SaveStats();
            StatsUpdated?.Invoke(CurrentStats);
        }
    }
}
