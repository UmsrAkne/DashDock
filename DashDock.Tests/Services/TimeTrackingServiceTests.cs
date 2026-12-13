using DashDock.Services;
using DashDock.Utils;

namespace DashDock.Tests.Services
{
    [TestFixture]
    public class TimeTrackingServiceTests
    {
        private AppSettings settings;
        private TimeTrackingService service;

        [SetUp]
        public void SetUp()
        {
            settings = new AppSettings
            {
                FrequentTaskNames = new List<string> { "#default task name", "Existing Task" },
            };
            service = new TimeTrackingService(settings);
        }

        [Test]
        public void GetFrequentTaskNames_初期設定のリストが返されること()
        {
            var taskNames = service.GetFrequentTaskNames();

            Assert.That(taskNames, Is.EquivalentTo(new[] { "#default task name", "Existing Task" }));
        }

        [Test]
        public void AddFrequentTaskName_新規タスク名を渡したとき_リストに追加されイベントが発火すること()
        {
            string? eventArg = null;
            var eventRaised = false;

            service.FrequentTaskNameAdded += (_, arg) =>
            {
                eventRaised = true;
                eventArg = arg;
            };

            service.AddFrequentTaskName("New Task");

            Assert.Multiple(() =>
            {
                Assert.That(service.GetFrequentTaskNames(), Does.Contain("New Task"));
                Assert.That(settings.FrequentTaskNames, Does.Contain("New Task"));
                Assert.That(eventRaised, Is.True);
                Assert.That(eventArg, Is.EqualTo("New Task"));
            });
        }

        [Test]
        public void AddFrequentTaskName_前後に空白がある新規タスク名を渡したとき_トリムされて追加されること()
        {
            string? eventArg = null;
            service.FrequentTaskNameAdded += (_, arg) => eventArg = arg;

            service.AddFrequentTaskName("   Spaced Task   ");

            Assert.Multiple(() =>
            {
                Assert.That(service.GetFrequentTaskNames(), Does.Contain("Spaced Task"));
                Assert.That(service.GetFrequentTaskNames(), Does.Not.Contain("   Spaced Task   "));
                Assert.That(eventArg, Is.EqualTo("Spaced Task"));
            });
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void AddFrequentTaskName_無効なタスク名を渡したとき_追加されずイベントも発火しないこと(string? invalidTaskName)
        {
            var eventRaised = false;
            service.FrequentTaskNameAdded += (_, _) => eventRaised = true;

            var initialCount = service.GetFrequentTaskNames().Count;

            service.AddFrequentTaskName(invalidTaskName!);

            Assert.Multiple(() =>
            {
                Assert.That(service.GetFrequentTaskNames().Count, Is.EqualTo(initialCount));
                Assert.That(eventRaised, Is.False);
            });
        }

        [TestCase("Existing Task")]
        [TestCase("existing task")]
        [TestCase("  EXISTING TASK  ")]
        public void AddFrequentTaskName_重複するタスク名を渡したとき_追加されずイベントも発火しないこと(string duplicateTaskName)
        {
            var eventRaised = false;
            service.FrequentTaskNameAdded += (_, _) => eventRaised = true;

            var initialCount = service.GetFrequentTaskNames().Count;

            service.AddFrequentTaskName(duplicateTaskName);

            Assert.Multiple(() =>
            {
                Assert.That(service.GetFrequentTaskNames().Count, Is.EqualTo(initialCount));
                Assert.That(eventRaised, Is.False);
            });
        }

        [Test]
        public void MockTimeTrackingService_AddFrequentTaskName_新規タスク名が追加されイベントが発火すること()
        {
            var mockService = new MockTimeTrackingService();
            string? eventArg = null;
            var eventRaised = false;

            mockService.FrequentTaskNameAdded += (_, arg) =>
            {
                eventRaised = true;
                eventArg = arg;
            };

            mockService.AddFrequentTaskName("New Mock Task");

            Assert.Multiple(() =>
            {
                Assert.That(mockService.GetFrequentTaskNames(), Does.Contain("New Mock Task"));
                Assert.That(eventRaised, Is.True);
                Assert.That(eventArg, Is.EqualTo("New Mock Task"));
            });
        }
    }
}
