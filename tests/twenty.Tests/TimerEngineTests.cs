using System;
using twenty.Models;
using Xunit;

namespace twenty.Tests
{
    public class TimerEngineTests
    {
        [Fact]
        public void InitialState_IsPaused_WithCorrectPlayDuration()
        {
            var settings = new AppSettings { PlayDurationMinutes = 20.0 };
            var engine = new TimerEngine(settings);

            Assert.Equal(TimerMode.Paused, engine.CurrentMode);
            Assert.False(engine.TimerActive);
            Assert.Equal(1200, engine.TimeLeft);
            Assert.Equal(1200, engine.TotalPhaseSeconds);
            Assert.Equal(0, engine.SnoozeCount);
        }

        [Fact]
        public void StartAndPause_ChangesStateCorrectly()
        {
            var settings = new AppSettings { PlayDurationMinutes = 30.0 };
            var engine = new TimerEngine(settings);

            engine.Start();
            Assert.Equal(TimerMode.Play, engine.CurrentMode);
            Assert.True(engine.TimerActive);

            engine.Pause();
            Assert.Equal(TimerMode.Paused, engine.CurrentMode);
            Assert.False(engine.TimerActive);

            engine.Start();
            Assert.Equal(TimerMode.Play, engine.CurrentMode);
            Assert.True(engine.TimerActive);
        }

        [Fact]
        public void Reset_RestoresPlayTimeAndSnoozeCount()
        {
            var settings = new AppSettings { PlayDurationMinutes = 25.0, SnoozeDurationMinutes = 5.0 };
            var engine = new TimerEngine(settings);

            engine.Start();
            engine.Snooze();
            Assert.Equal(1, engine.SnoozeCount);
            Assert.Equal(TimerMode.Snoozed, engine.CurrentMode);

            engine.Reset();
            Assert.Equal(TimerMode.Paused, engine.CurrentMode);
            Assert.False(engine.TimerActive);
            Assert.Equal(0, engine.SnoozeCount);
            Assert.Equal(1500, engine.TimeLeft);
        }

        [Fact]
        public void Snooze_RespectsMaxSnoozes()
        {
            var settings = new AppSettings
            {
                PlayDurationMinutes = 20.0,
                SnoozeDurationMinutes = 5.0,
                BreakDurationSeconds = 60,
                MaxSnoozes = 2
            };
            var engine = new TimerEngine(settings);

            bool breakSnoozedFired = false;
            engine.BreakSnoozed += () => breakSnoozedFired = true;

            // Snooze 1
            engine.Snooze();
            Assert.True(breakSnoozedFired);
            Assert.Equal(TimerMode.Snoozed, engine.CurrentMode);
            Assert.Equal(1, engine.SnoozeCount);
            Assert.Equal(300, engine.TimeLeft);

            // Snooze 2
            engine.Snooze();
            Assert.Equal(TimerMode.Snoozed, engine.CurrentMode);
            Assert.Equal(2, engine.SnoozeCount);

            // Snooze 3 (exceeds MaxSnoozes = 2) -> should force break
            engine.Snooze();
            Assert.Equal(TimerMode.Break, engine.CurrentMode);
            Assert.Equal(60, engine.TimeLeft);
        }

        [Fact]
        public void DoneBreak_FiresBreakCompleted_AndResetsToPlay()
        {
            var settings = new AppSettings { PlayDurationMinutes = 20.0, BreakDurationSeconds = 60 };
            var engine = new TimerEngine(settings);

            bool completedFired = false;
            engine.BreakCompleted += () => completedFired = true;

            engine.StartBreak();
            Assert.Equal(TimerMode.Break, engine.CurrentMode);
            Assert.Equal(60, engine.TimeLeft);

            engine.DoneBreak();
            Assert.True(completedFired);
            Assert.Equal(TimerMode.Play, engine.CurrentMode);
            Assert.Equal(1200, engine.TimeLeft);
            Assert.Equal(0, engine.SnoozeCount);
        }

        [Fact]
        public void SkipBreak_FiresBreakSkipped_AndResetsToPlay()
        {
            var settings = new AppSettings { PlayDurationMinutes = 20.0, BreakDurationSeconds = 60 };
            var engine = new TimerEngine(settings);

            bool skippedFired = false;
            engine.BreakSkipped += () => skippedFired = true;

            engine.StartBreak();
            engine.SkipBreak();

            Assert.True(skippedFired);
            Assert.Equal(TimerMode.Play, engine.CurrentMode);
            Assert.Equal(1200, engine.TimeLeft);
            Assert.Equal(0, engine.SnoozeCount);
        }
    }
}
