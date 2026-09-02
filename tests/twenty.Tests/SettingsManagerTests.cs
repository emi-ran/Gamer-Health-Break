using System;
using twenty.Models;
using twenty.Services;
using Xunit;

namespace twenty.Tests
{
    public class SettingsManagerTests
    {
        [Fact]
        public void DefaultSettings_HaveExpectedValues()
        {
            var settings = new AppSettings();

            Assert.Equal(30.0, settings.PlayDurationMinutes);
            Assert.Equal(60, settings.BreakDurationSeconds);
            Assert.True(settings.SoundEnabled);
            Assert.True(settings.PrewarningEnabled);
            Assert.True(settings.OverlayEnabled);
            Assert.Equal("TopRight", settings.OverlayPosition);
            Assert.Equal("en", settings.Locale);
            Assert.Equal(5.0, settings.SnoozeDurationMinutes);
            Assert.Equal(3, settings.MaxSnoozes);
            Assert.False(settings.AutoStartWithWindows);
        }

        [Fact]
        public void SaveAndLoad_RoundtripsSuccessfully()
        {
            var original = new AppSettings
            {
                PlayDurationMinutes = 35.0,
                BreakDurationSeconds = 180,
                SoundEnabled = false,
                PrewarningEnabled = false,
                OverlayEnabled = true,
                OverlayPosition = "BottomLeft",
                Locale = "tr",
                SnoozeDurationMinutes = 10.0,
                MaxSnoozes = 5,
                AutoStartWithWindows = true
            };

            SettingsManager.SaveSettings(original);
            var loaded = SettingsManager.LoadSettings();

            Assert.Equal(35.0, loaded.PlayDurationMinutes);
            Assert.Equal(180, loaded.BreakDurationSeconds);
            Assert.False(loaded.SoundEnabled);
            Assert.False(loaded.PrewarningEnabled);
            Assert.True(loaded.OverlayEnabled);
            Assert.Equal("BottomLeft", loaded.OverlayPosition);
            Assert.Equal("tr", loaded.Locale);
            Assert.Equal(10.0, loaded.SnoozeDurationMinutes);
            Assert.Equal(5, loaded.MaxSnoozes);
            Assert.True(loaded.AutoStartWithWindows);
        }
    }
}
