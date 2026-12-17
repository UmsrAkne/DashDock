using DashDock.Services;
using DashDock.Services.Memos;
using DashDock.Utils;
using DashDock.ViewModels;
using Moq;

namespace DashDock.Tests.ViewModels
{
    [TestFixture]
    public class ToolAreaNotificationTests
    {
        private static IEnumerable<IToolAreaViewModel> CreateViewModels()
        {
            var trackingServiceMock = new Mock<ITimeTrackingService>();
            trackingServiceMock.Setup(s => s.GetFrequentTaskNames()).Returns(new List<string>());

            yield return new SettingAreaViewModel();
            yield return new NoteAreaViewModel(new AppSettings());
            yield return new QuickPostAreaViewModel(new Mock<IMemosApiClient>().Object);
            yield return new TrackingToolAreaViewModel(trackingServiceMock.Object);
            yield return new PointAreaViewModel(new Mock<IPointService>().Object);
            yield return new TimeTrackingAreaViewModel(new Mock<ITimeTrackingService>().Object);
            yield return new ImageGalleryAreaViewModel(new Mock<IMemosApiClient>().Object,
                new Mock<LocalImageCacheService>().Object);
        }

        [TestCaseSource(nameof(CreateViewModels))]
        public void InitialState_HasErrorはFalseでNotificationMessageは空文字であること(IToolAreaViewModel vm)
        {
            Assert.Multiple(() =>
            {
                Assert.That(vm.HasError, Is.False);
                Assert.That(vm.NotificationMessage, Is.Empty);
            });

            if (vm is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        [TestCaseSource(nameof(CreateViewModels))]
        public void SetError_HasErrorがTrueになりNotificationMessageが設定されること(IToolAreaViewModel vm)
        {
            var changedProperties = new List<string>();
            if (vm is System.ComponentModel.INotifyPropertyChanged notify)
            {
                notify.PropertyChanged += (sender, args) =>
                {
                    if (args.PropertyName != null)
                    {
                        changedProperties.Add(args.PropertyName);
                    }
                };
            }

            const string errorMessage = "エラーが発生しました";
            vm.SetError(errorMessage);

            Assert.Multiple(() =>
            {
                Assert.That(vm.HasError, Is.True);
                Assert.That(vm.NotificationMessage, Is.EqualTo(errorMessage));
                Assert.That(changedProperties, Does.Contain(nameof(IToolAreaViewModel.HasError)));
                Assert.That(changedProperties, Does.Contain(nameof(IToolAreaViewModel.NotificationMessage)));
            });

            if (vm is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        [TestCaseSource(nameof(CreateViewModels))]
        public void AcknowledgeNotificationCommand_実行時にHasErrorがFalseに戻りNotificationMessageは保持されること(
            IToolAreaViewModel vm)
        {
            const string errorMessage = "通知確認テスト";
            vm.SetError(errorMessage);

            Assert.Multiple(() =>
            {
                Assert.That(vm.HasError, Is.True);
                Assert.That(vm.NotificationMessage, Is.EqualTo(errorMessage));
            });

            vm.AcknowledgeNotificationCommand.Execute();

            Assert.Multiple(() =>
            {
                Assert.That(vm.HasError, Is.False);
                Assert.That(vm.NotificationMessage, Is.EqualTo(errorMessage));
            });

            if (vm is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}