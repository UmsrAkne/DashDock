using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using DashDock.Models;
using DashDock.Utils;

namespace DashDock.Services
{
    public class TimeTrackingService : ITimeTrackingService
    {
        private const string ApiEndPoint = "/api/elite-tasks/active-task";
        private const string ShiftTaskEndPoint = $"/shift-task";
        private readonly static HttpClient HttpClient = new();
        private readonly AppSettings settings;
        private readonly string serverIpv4Address;
        private readonly int port;
        private readonly List<string> frequentTaskNames;

        public TimeTrackingService(AppSettings settings)
        {
            this.settings = settings;
            Console.WriteLine("TimeTrackingService created");
            Console.WriteLine($"Settings hash:{settings.GetHashCode()}");
            serverIpv4Address = settings.TimeTrackingServerIpv4;
            port = settings.TimeTrackingApiPort;
            frequentTaskNames = settings.FrequentTaskNames;
        }

        public event EventHandler<string>? FrequentTaskNameAdded;

        public async Task PostTimeEntryAsync(TimeEntry timeEntry)
        {
            try
            {
                var url = $"http://{serverIpv4Address}:{port}{ShiftTaskEndPoint}";
                var request = new TaskStartRequest()
                {
                    Description = timeEntry.Description,
                    Minutes = (int)timeEntry.StartOffset.TotalMinutes,
                };

                // サーバー側の @app.post("/shift-task") に合わせて POST リクエストを送信
                var response = await HttpClient.PostAsJsonAsync(url, request);
                response.EnsureSuccessStatusCode();

                var responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Task shifted and started successfully: {responseBody}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error shifting task: {ex.Message}");
                throw;
            }
        }

        public async Task<TimeEntry?> GetCurrentTimeEntryAsync()
        {
            try
            {
                var url = $"http://{serverIpv4Address}:{port}{ApiEndPoint}";
                var response = await HttpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var str = await response.Content.ReadAsStringAsync();
                Console.WriteLine(str);

                var eliteTask = await response.Content.ReadFromJsonAsync<TimeEntryResponse>();
                if (eliteTask == null)
                {
                    return new TimeEntry();
                }

                return new TimeEntry
                {
                    StartTime = DateTimeOffset.FromUnixTimeSeconds((long)eliteTask.T1).LocalDateTime,
                    EndTime = DateTimeOffset.FromUnixTimeSeconds((long)eliteTask.T2).LocalDateTime,
                    Description = eliteTask.Ds ?? string.Empty,
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching active task: {ex.Message}");
                return new TimeEntry();
            }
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
            settings.Save();
            FrequentTaskNameAdded?.Invoke(this, trimmed);
        }

        private class TaskStartRequest
        {
            // ReSharper disable once UnusedMember.Local
            // 使ってないように見えて使ってる
            [JsonPropertyName("key")]
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public string? Key { get; set; }

            // ReSharper disable once UnusedAutoPropertyAccessor.Local
            [JsonPropertyName("ds")]
            public string Description { get; set; } = string.Empty;

            // ReSharper disable once UnusedAutoPropertyAccessor.Local
            [JsonPropertyName("minutes")]
            public int Minutes { get; set; }
        }
    }
}