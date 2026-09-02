using System;
using twenty.Services;
using Xunit;

namespace twenty.Tests
{
    public class StatsServiceTests
    {
        [Fact]
        public void RecordBreakCompleted_IncrementsCounter()
        {
            var service = new StatsService();
            int initial = service.CurrentStats.CompletedBreaks;

            service.RecordBreakCompleted();

            Assert.Equal(initial + 1, service.CurrentStats.CompletedBreaks);
        }

        [Fact]
        public void RecordBreakSnoozed_IncrementsCounter()
        {
            var service = new StatsService();
            int initial = service.CurrentStats.SnoozedBreaks;

            service.RecordBreakSnoozed();

            Assert.Equal(initial + 1, service.CurrentStats.SnoozedBreaks);
        }

        [Fact]
        public void AddFocusedSeconds_IncrementsSeconds()
        {
            var service = new StatsService();
            int initial = service.CurrentStats.TotalFocusedSeconds;

            service.AddFocusedSeconds(120);

            Assert.Equal(initial + 120, service.CurrentStats.TotalFocusedSeconds);
        }
    }
}
