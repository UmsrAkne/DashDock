using System.Net;
using DashDock.Services;
using Moq;
using Moq.Protected;

namespace DashDock.Tests.Services
{
    [TestFixture]
    public class GitHubPublicContributionServiceTests
    {
        [Test]
        public void Constructor_HttpClientがNullの場合_ArgumentNullExceptionがスローされること()
        {
            Assert.Throws<ArgumentNullException>(() => new GitHubPublicContributionService(null!));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public async Task GetPublicContributionsAsync_ユーザー名が無効な場合_空のカレンダーが返ること(string? invalidUserName)
        {
            // Arrange
            using var httpClient = new HttpClient();
            var service = new GitHubPublicContributionService(httpClient);

            // Act
            var result = await service.GetPublicContributionsAsync(invalidUserName!);

            // Assert
            Assert.That(result, Is.Not.Null);

            var today = DateTime.Today;
            var expectedDaysCount = DateTime.DaysInMonth(today.Year, today.Month);
            var allDays = result.Weeks.SelectMany(w => w.Days).ToList();

            Assert.Multiple(() =>
            {
                // 総合計が 0 であること
                Assert.That(result.TotalContributions, Is.EqualTo(0));

                // 当月の日数分のデータが存在すること
                Assert.That(allDays.Count, Is.EqualTo(expectedDaysCount));

                // すべての日の Count と Level が 0 であること
                Assert.That(allDays.All(d => d.Count == 0), Is.True);
                Assert.That(allDays.All(d => d.Level == 0), Is.True);

                // 先頭の日付が当月1日、末尾の日付が当月末日であること
                Assert.That(allDays.First().Date, Is.EqualTo(new DateTime(today.Year, today.Month, 1)));
                Assert.That(allDays.Last().Date, Is.EqualTo(new DateTime(today.Year, today.Month, expectedDaysCount)));
            });
        }

        [Test]
        public async Task GetPublicContributionsAsync_HTTPステータスが失敗の場合_Nullが返されること()
        {
            // Arrange
            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NotFound,
                });

            using var httpClient = new HttpClient(handlerMock.Object);
            var service = new GitHubPublicContributionService(httpClient);

            // Act
            var result = await service.GetPublicContributionsAsync("nonexistent-user");

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetPublicContributionsAsync_正常なHTMLが返された場合_カレンダー情報が正しくパースされること()
        {
            // Arrange
            var html = """
            <html>
            <body>
                <h2>
                    1,234 contributions in the last year
                </h2>
                <table>
                    <tbody>
                        <tr>
                            <td data-date="2025-01-01" data-level="1" id="contribution-day-component-0-0"></td>
                            <td data-date="2025-01-02" data-level="2" id="contribution-day-component-0-1"></td>
                            <td data-date="2025-01-03" data-level="0" id="contribution-day-component-0-2"></td>
                            <td data-date="2025-01-04" data-level="3" id="contribution-day-component-0-3"></td>
                            <td data-date="2025-01-05" data-level="4" id="contribution-day-component-0-4"></td>
                            <td data-date="2025-01-06" data-level="2" id="contribution-day-component-0-5"></td>
                            <td data-date="2025-01-07" data-level="1" id="contribution-day-component-0-6"></td>
                            <td data-date="2025-01-08" data-level="0" id="contribution-day-component-1-0"></td>
                        </tr>
                    </tbody>
                </table>
                <tool-tip for="contribution-day-component-0-0">1 contribution on January 1, 2025</tool-tip>
                <tool-tip for="contribution-day-component-0-1">3 contributions on January 2, 2025</tool-tip>
                <tool-tip for="contribution-day-component-0-2">No contributions on January 3, 2025</tool-tip>
                <tool-tip for="contribution-day-component-0-3">5 contributions on January 4, 2025</tool-tip>
                <tool-tip for="contribution-day-component-0-4">12 contributions on January 5, 2025</tool-tip>
                <tool-tip for="contribution-day-component-0-5">4 contributions on January 6, 2025</tool-tip>
                <tool-tip for="contribution-day-component-0-6">2 contributions on January 7, 2025</tool-tip>
                <tool-tip for="contribution-day-component-1-0">No contributions on January 8, 2025</tool-tip>
            </body>
            </html>
            """;

            HttpRequestMessage? capturedRequest = null;
            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequest = req)
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(html, System.Text.Encoding.UTF8, "text/html"),
                });

            using var httpClient = new HttpClient(handlerMock.Object);
            var service = new GitHubPublicContributionService(httpClient);

            // Act
            var result = await service.GetPublicContributionsAsync("testuser");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.TotalContributions, Is.EqualTo(1234));
                Assert.That(result.Weeks, Has.Count.EqualTo(2));
                Assert.That(result.Weeks[0].Days, Has.Count.EqualTo(7));
                Assert.That(result.Weeks[1].Days, Has.Count.EqualTo(1));

                // 1日目: 2025-01-01, Level 1, Count 1
                var day0 = result.Weeks[0].Days[0];
                Assert.That(day0.Date, Is.EqualTo(new DateTime(2025, 1, 1)));
                Assert.That(day0.Level, Is.EqualTo(1));
                Assert.That(day0.Count, Is.EqualTo(1));

                // 2日目: 2025-01-02, Level 2, Count 3
                var day1 = result.Weeks[0].Days[1];
                Assert.That(day1.Date, Is.EqualTo(new DateTime(2025, 1, 2)));
                Assert.That(day1.Level, Is.EqualTo(2));
                Assert.That(day1.Count, Is.EqualTo(3));

                // 3日目: 2025-01-03, Level 0, Count 0 (No contributions)
                var day2 = result.Weeks[0].Days[2];
                Assert.That(day2.Date, Is.EqualTo(new DateTime(2025, 1, 3)));
                Assert.That(day2.Level, Is.EqualTo(0));
                Assert.That(day2.Count, Is.EqualTo(0));

                // リクエストURLとUser-Agentの検証
                Assert.That(capturedRequest, Is.Not.Null);
                Assert.That(capturedRequest!.RequestUri?.ToString(), Is.EqualTo("https://github.com/users/testuser/contributions"));
                Assert.That(capturedRequest.Headers.UserAgent.ToString(), Does.Contain("Mozilla/5.0"));
            });
        }
    }
}