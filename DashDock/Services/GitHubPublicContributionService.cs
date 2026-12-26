using System.Globalization;
using System.Net.Http;
using System.Text.RegularExpressions;
using DashDock.Models;

namespace DashDock.Services
{
    public class GitHubPublicContributionService : IGitHubContributionService
    {
        // <td ... data-date="2025-01-01" data-level="2" id="contribution-day-component-0-0" ...>
        private readonly static Regex TdRegex = new (
            @"<td\b(?=[^>]*\bdata-date=""(?<date>\d{4}-\d{2}-\d{2})"")(?=[^>]*\bdata-level=""(?<level>\d+)"")(?:(?=[^>]*\bid=""(?<id>[^""]+)""))?[^>]*>",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // <tool-tip for="contribution-day-component-0-0"...>3 contributions on ...</tool-tip> または No contributions
        private readonly static Regex TooltipRegex = new (
            @"<tool-tip[^>]*?for=""(?<id>[^""]+)""[^>]*?>(?<count>\d+|No)\s+contribution",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // 年間合計: 1,234 contributions in the last year
        private readonly static Regex TotalRegex = new (
            @"(?<total>[\d,]+)\s+contributions?\s+in\s+the\s+last\s+year",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private readonly HttpClient httpClient;

        public GitHubPublicContributionService(HttpClient httpClient)
        {
            this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public async Task<ContributionCalendar?> GetPublicContributionsAsync(
            string userName,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return EmptyCalender();
            }

            var url = $"https://github.com/users/{userName}/contributions";
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

            using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var html = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return ParseContributionsHtml(html);
        }

        private static ContributionCalendar EmptyCalender()
        {
            var today = DateTime.Today;
            var startDate = new DateTime(today.Year, today.Month, 1);
            var daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            var endDate = new DateTime(today.Year, today.Month, daysInMonth);

            var calendar = new ContributionCalendar
            {
                TotalContributions = 0,
                Weeks = new List<ContributionWeek>(),
            };

            var currentWeek = new ContributionWeek();
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                currentWeek.Days.Add(new ContributionDay
                {
                    Date = date,
                    Count = 0,
                    Level = 0,
                });

                // 7日ごとに1つの週として追加
                if (currentWeek.Days.Count == 7)
                {
                    calendar.Weeks.Add(currentWeek);
                    currentWeek = new ContributionWeek();
                }
            }

            // 月末の端数（最後の週）があれば追加
            if (currentWeek.Days.Count > 0)
            {
                calendar.Weeks.Add(currentWeek);
            }

            return calendar;
        }

        private static ContributionCalendar ParseContributionsHtml(string html)
        {
            var calendar = new ContributionCalendar();

            // 合計コントリビューション数の取得
            var totalMatch = TotalRegex.Match(html);
            if (totalMatch.Success)
            {
                var totalString = totalMatch.Groups["total"].Value.Replace(",", string.Empty);
                if (int.TryParse(totalString, out var total))
                {
                    calendar.TotalContributions = total;
                }
            }

            // ツールチップのIDとカウントのマッピングを作成
            var countMap = new Dictionary<string, int>();
            foreach (Match tooltipMatch in TooltipRegex.Matches(html))
            {
                var id = tooltipMatch.Groups["id"].Value;
                var countStr = tooltipMatch.Groups["count"].Value;
                var count = countStr.Equals("No", StringComparison.OrdinalIgnoreCase) ? 0 : int.Parse(countStr);
                countMap[id] = count;
            }

            // 各日（マス目）の抽出
            var currentWeek = new ContributionWeek();
            foreach (Match match in TdRegex.Matches(html))
            {
                var dateStr = match.Groups["date"].Value;
                var levelStr = match.Groups["level"].Value;
                var id = match.Groups["id"].Value;

                var date = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                var level = int.Parse(levelStr);
                countMap.TryGetValue(id, out var count);

                var day = new ContributionDay
                {
                    Date = date,
                    Level = level,
                    Count = count,
                };

                currentWeek.Days.Add(day);

                // 日曜日で週を区切る（7日分溜まったら新しい週へ）
                if (currentWeek.Days.Count == 7)
                {
                    calendar.Weeks.Add(currentWeek);
                    currentWeek = new ContributionWeek();
                }
            }

            // 残りの日数があれば追加
            if (currentWeek.Days.Count > 0)
            {
                calendar.Weeks.Add(currentWeek);
            }

            return calendar;
        }
    }
}