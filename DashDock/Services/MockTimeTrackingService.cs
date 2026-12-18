using DashDock.Models;

namespace DashDock.Services
{
    public class MockTimeTrackingService : ITimeTrackingService
    {
        private readonly List<string> frequentTaskNames =
        [
            "Test Task1",
            "Test Task2",
            "Task3",
            "Fail",
        ];

        public event EventHandler<string>? FrequentTaskNameAdded;

        public Task PostTimeEntryAsync(TimeEntry timeEntry)
        {
            if (timeEntry.Description.Contains("Fail"))
            {
                throw new Exception("Failed to post time entry");
            }

            Console.WriteLine($"PostTimeEntryAsync called: {timeEntry.Description}");

            return Task.CompletedTask;
        }

        public Task<TimeEntry> GetCurrentTimeEntryAsync()
        {
            Console.WriteLine("GetCurrentTimeEntryAsync called");

            const int timeOffset = 10;
            var te = new TimeEntry()
            {
                StartTime = DateTime.Now.AddMinutes(-timeOffset),
                EndTime = DateTime.Now.AddMinutes(-timeOffset),
                Description = $"Mock Time Entry ({timeOffset}分前に開始)",
            };

            return Task.FromResult(te);
        }

        public List<string> GetFrequentTaskNames()
        {
            return frequentTaskNames;
        }

        public void AddFrequentTaskName(string taskName)
        {
            if (string.IsNullOrWhiteSpace(taskName))
            {
                return;
            }

            var trimmed = taskName.Trim();
            if (frequentTaskNames.Any(t => string.Equals(t, trimmed, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }

            frequentTaskNames.Add(trimmed);
            FrequentTaskNameAdded?.Invoke(this, trimmed);
        }
    }
}