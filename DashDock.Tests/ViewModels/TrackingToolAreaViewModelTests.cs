using DashDock.Models;
using DashDock.Services;
using DashDock.ViewModels;
using Moq;

namespace DashDock.Tests.ViewModels
{
    [TestFixture]
    public class TrackingToolAreaViewModelTests
    {
        private Mock<ITimeTrackingService> timeTrackingServiceMock;

        [SetUp]
        public void SetUp()
        {
            timeTrackingServiceMock = new Mock<ITimeTrackingService>();
            timeTrackingServiceMock
                .Setup(s => s.GetFrequentTaskNames())
                .Returns(new List<string> { "#default task name", "Existing Task" });
        }

        [Test]
        public void Constructor_FrequentTaskNamesとSelectedTaskNameが初期化されること()
        {
            var vm = new TrackingToolAreaViewModel(timeTrackingServiceMock.Object);

            Assert.Multiple(() =>
            {
                Assert.That(vm.FrequentTaskNames, Is.EquivalentTo(new[] { "#default task name", "Existing Task" }));
                Assert.That(vm.SelectedTaskName, Is.EqualTo("#default task name"));
            });

            vm.Dispose();
        }

        [Test]
        public void FrequentTaskNameAdded_イベント受信時_FrequentTaskNamesに新規タスク名が追加されること()
        {
            var vm = new TrackingToolAreaViewModel(timeTrackingServiceMock.Object);

            timeTrackingServiceMock.Raise(s => s.FrequentTaskNameAdded += null, timeTrackingServiceMock.Object, "Brand New Task");

            Assert.That(vm.FrequentTaskNames, Does.Contain("Brand New Task"));

            vm.Dispose();
        }

        [Test]
        public void FrequentTaskNameAdded_重複タスク名のイベント受信時_重複して追加されないこと()
        {
            var vm = new TrackingToolAreaViewModel(timeTrackingServiceMock.Object);
            var initialCount = vm.FrequentTaskNames.Count;

            timeTrackingServiceMock.Raise(s => s.FrequentTaskNameAdded += null, timeTrackingServiceMock.Object, "existing task");

            Assert.That(vm.FrequentTaskNames.Count, Is.EqualTo(initialCount));

            vm.Dispose();
        }

        [Test]
        public async Task StartTrackingAsyncCommand_新規タスク名入力時_AddFrequentTaskNameとPostTimeEntryAsyncが実行されること()
        {
            TimeEntry? postedEntry = null;
            timeTrackingServiceMock
                .Setup(s => s.PostTimeEntryAsync(It.IsAny<TimeEntry>()))
                .Callback<TimeEntry>(e => postedEntry = e)
                .Returns(Task.CompletedTask);

            var vm = new TrackingToolAreaViewModel(timeTrackingServiceMock.Object)
            {
                SelectedTaskName = "Custom User Task",
                OffsetTimeMinutes = 15,
            };

            await vm.StartTrackingAsyncCommand.ExecuteAsync(null);

            Assert.Multiple(() =>
            {
                timeTrackingServiceMock.Verify(s => s.AddFrequentTaskName("Custom User Task"), Times.Once);
                timeTrackingServiceMock.Verify(s => s.PostTimeEntryAsync(It.IsAny<TimeEntry>()), Times.Once);
                Assert.That(postedEntry, Is.Not.Null);
                Assert.That(postedEntry!.Description, Is.EqualTo("Custom User Task"));
                Assert.That(postedEntry.StartOffset, Is.EqualTo(TimeSpan.FromMinutes(15)));
                Assert.That(vm.OffsetTimeMinutes, Is.EqualTo(0));
            });

            vm.Dispose();
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public async Task StartTrackingAsyncCommand_無効なSelectedTaskName時_処理が中断されること(string? invalidTaskName)
        {
            var vm = new TrackingToolAreaViewModel(timeTrackingServiceMock.Object)
            {
                SelectedTaskName = invalidTaskName,
            };

            await vm.StartTrackingAsyncCommand.ExecuteAsync(null);

            Assert.Multiple(() =>
            {
                timeTrackingServiceMock.Verify(s => s.AddFrequentTaskName(It.IsAny<string>()), Times.Never);
                timeTrackingServiceMock.Verify(s => s.PostTimeEntryAsync(It.IsAny<TimeEntry>()), Times.Never);
            });

            vm.Dispose();
        }

        [Test]
        public void Dispose_イベントの購読が解除されること()
        {
            var vm = new TrackingToolAreaViewModel(timeTrackingServiceMock.Object);
            var initialCount = vm.FrequentTaskNames.Count;

            vm.Dispose();

            timeTrackingServiceMock.Raise(s => s.FrequentTaskNameAdded += null, timeTrackingServiceMock.Object, "After Dispose Task");

            Assert.That(vm.FrequentTaskNames.Count, Is.EqualTo(initialCount));
        }
    }
}
