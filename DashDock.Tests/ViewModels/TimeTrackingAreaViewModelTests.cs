using DashDock.Models;
using DashDock.Services;
using DashDock.ViewModels;
using Moq;

namespace DashDock.Tests.ViewModels
{
    [TestFixture]
    public class TimeTrackingAreaViewModelTests
    {
        private Mock<ITimeTrackingService> timeTrackingServiceMock;

        [SetUp]
        public void SetUp()
        {
            timeTrackingServiceMock = new Mock<ITimeTrackingService>();
        }

        [Test]
        public async Task InitializeAsyncCommand_有効なDescriptionを持つエントリー取得時_AddFrequentTaskNameが呼び出されること()
        {
            // Arrange
            var entry = new TimeEntry
            {
                StartTime = DateTime.Now.AddMinutes(-15),
                Description = "Working on Project X",
            };

            timeTrackingServiceMock
                .Setup(s => s.GetCurrentTimeEntryAsync())
                .ReturnsAsync(entry);

            var vm = new TimeTrackingAreaViewModel(timeTrackingServiceMock.Object);

            // Act
            var task = vm.InitializeAsyncCommand.ExecuteAsync(null);
            await Task.Delay(200);

            // Assert
            Assert.That(vm.CurrentEntry, Is.EqualTo(entry));
            timeTrackingServiceMock.Verify(s => s.AddFrequentTaskName("Working on Project X"), Times.Once);

            vm.Dispose();
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public async Task InitializeAsyncCommand_無効なDescriptionのエントリー取得時_AddFrequentTaskNameが呼び出されないこと(string? invalidDescription)
        {
            // Arrange
            var entry = new TimeEntry
            {
                StartTime = DateTime.Now.AddMinutes(-5),
                Description = invalidDescription!,
            };

            timeTrackingServiceMock
                .Setup(s => s.GetCurrentTimeEntryAsync())
                .ReturnsAsync(entry);

            var vm = new TimeTrackingAreaViewModel(timeTrackingServiceMock.Object);

            // Act
            var task = vm.InitializeAsyncCommand.ExecuteAsync(null);
            await Task.Delay(200);

            // Assert
            timeTrackingServiceMock.Verify(s => s.AddFrequentTaskName(It.IsAny<string>()), Times.Never);

            vm.Dispose();
        }

        [Test]
        public void InitializeAsyncCommand_例外発生時に例外がハンドリングされること()
        {
            // Arrange
            timeTrackingServiceMock
                .Setup(s => s.GetCurrentTimeEntryAsync())
                .ThrowsAsync(new HttpRequestException("Server error"));

            var vm = new TimeTrackingAreaViewModel(timeTrackingServiceMock.Object);

            // Act & Assert
            Assert.DoesNotThrowAsync(async () =>
            {
                var task = vm.InitializeAsyncCommand.ExecuteAsync(null);
                await Task.Delay(200);
            });

            vm.Dispose();
        }
    }
}
