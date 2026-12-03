using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using DashDock.Models;
using DashDock.Utils;

namespace DashDock.Services
{
    public class TimeTrackingService : ITimeTrackingService
    {
        private const string BaseApiEndPoint = "/api/elite-tasks";
        private const string ApiEndPoint = "/api/elite-tasks/active-task";
        private const string StartTaskEndPoint = $"{BaseApiEndPoint}/start";
        private readonly static HttpClient HttpClient = new();
        private readonly string serverIpv4Address;
        private readonly int port;

        public TimeTrackingService(AppSettings settings)
        {
            Console.WriteLine("TimeTrackingService created");
            Console.WriteLine($"Settings hash:{settings.GetHashCode()}");
            serverIpv4Address = settings.TimeTrackingServerIpv4;
            port = settings.TimeTrackingApiPort;
        }

        public async Task PostTimeEntryAsync(TimeEntry timeEntry)
        {
            try
            {
                var url = $"http://{serverIpv4Address}:{port}{StartTaskEndPoint}";

                var request = new TaskStartRequest
                {
                    // Key は自動採番
                    Description = timeEntry.Description,
                };

                // サーバー側の @router.put("/start") に合わせて PUT リクエストを送信
                var response = await HttpClient.PutAsJsonAsync(url, request);
                response.EnsureSuccessStatusCode();

                var responseBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Task started successfully: {responseBody}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting task: {ex.Message}");
                throw;
            }
        }

        public async Task<TimeEntry> GetCurrentTimeEntryAsync()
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

        private class TaskStartRequest
        {
            [JsonPropertyName("key")]
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public string? Key { get; set; }

            [JsonPropertyName("ds")]
            public string Description { get; set; } = string.Empty;
        }
    }
}