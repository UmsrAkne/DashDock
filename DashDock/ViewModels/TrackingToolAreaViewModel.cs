using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using DashDock.Models;
using DashDock.Services;
using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public sealed class TrackingToolAreaViewModel : BindableBase, IToolAreaViewModel, IDisposable
    {
        private readonly ITimeTrackingService service;
        private DelegateCommand? acknowledgeNotificationCommand;
        private bool disposed;
        private CancellationTokenSource? errorCts;
        private bool hasError;
        private bool isBusy;
        private string notificationMessage = string.Empty;
        private int offsetTimeMinutes;
        private string? selectedTaskName;
        private AsyncRelayCommand? startTrackingCommand;
        private bool visible;
        private DelegateCommand<int?>? adjustOffsetCommand;

        public TrackingToolAreaViewModel()
        {
            // xaml プレビューを表示するために必要。普通にアプリを起動する場合は実行されない。
            Console.WriteLine("[WARN] TrackingToolAreaViewModel() execution!");
            Console.WriteLine(" - 通常、デフォルトコンストラクタは実行されません。DI などで問題が起こっている可能性があります。");
            service = new MockTimeTrackingService();
            FrequentTaskNames = new ObservableCollection<string>(service.GetFrequentTaskNames());
            SelectedTaskName = FrequentTaskNames.FirstOrDefault();
            service.FrequentTaskNameAdded += OnFrequentTaskNameAdded;
        }

        public TrackingToolAreaViewModel(ITimeTrackingService service)
        {
            Console.WriteLine("TrackingToolAreaViewModel created");

            this.service = service;
            Console.WriteLine($"injected service: {service}");
            FrequentTaskNames = new ObservableCollection<string>(service.GetFrequentTaskNames());
            SelectedTaskName = FrequentTaskNames.FirstOrDefault();
            service.FrequentTaskNameAdded += OnFrequentTaskNameAdded;
        }

        public ObservableCollection<string> FrequentTaskNames { get; set; } = new ();

        public int OffsetTimeMinutes { get => offsetTimeMinutes; set => SetProperty(ref offsetTimeMinutes, value); }

        public string? SelectedTaskName
        {
            get => selectedTaskName;
            set
            {
                if (SetProperty(ref selectedTaskName, value))
                {
                    RaisePropertyChanged(nameof(IsStartButtonEnabled));
                }
            }
        }

        public AsyncRelayCommand StartTrackingAsyncCommand =>
            startTrackingCommand ??= new AsyncRelayCommand(async () =>
            {
                if (string.IsNullOrWhiteSpace(SelectedTaskName))
                {
                    return;
                }

                var taskName = SelectedTaskName.Trim();
                service.AddFrequentTaskName(taskName);

                var entry = new TimeEntry
                {
                    StartTime = DateTime.Now,
                    EndTime = default,
                    Description = taskName,
                    StartOffset = TimeSpan.FromMinutes(OffsetTimeMinutes),
                };

                IsBusy = true;
                try
                {
                    await StartTrackingAsync(entry);
                    await Task.Delay(3000);
                }
                catch (Exception e)
                {
                    ShowTemporaryError("トラッキングの開始に失敗しました。");
                    SetError("トラッキングの開始に失敗しました。");
                    Console.WriteLine(e);
                    Console.WriteLine("TrackingToolAreaViewModel: 投稿失敗");
                }
                finally
                {
                    OffsetTimeMinutes = 0;
                    IsBusy = false;
                }
            });

        public bool IsStartButtonEnabled => !string.IsNullOrWhiteSpace(SelectedTaskName) && !IsBusy;

        public string Id { get; set; } = "TrackingToolArea";

        public string Header { get; set; } = "TrackingToolArea";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Stopwatch;

        public bool CanExpand { get; set; }

        public bool HasError { get => hasError; private set => SetProperty(ref hasError, value); }

        public string NotificationMessage
        {
            get => notificationMessage;
            set => SetProperty(ref notificationMessage, value);
        }

        public DelegateCommand AcknowledgeNotificationCommand =>
            acknowledgeNotificationCommand ??= new DelegateCommand(() =>
            {
                HasError = false;
            });

        public DelegateCommand<int?> AdjustOffsetCommand =>
            adjustOffsetCommand ??= new ((val) =>
            {
                if (val == null)
                {
                    return;
                }

                OffsetTimeMinutes += val.Value;
            });

        private bool IsBusy
        {
            get => isBusy;
            set
            {
                if (SetProperty(ref isBusy, value))
                {
                    // 処理中フラグが変わったらボタン有効状態の変更を通知
                    RaisePropertyChanged(nameof(IsStartButtonEnabled));
                }
            }
        }

        public void Dispose()
        {
            Dispose(true);
        }

        public void SetError(string message)
        {
            NotificationMessage = message;
            HasError = true;
        }

        private void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    service.FrequentTaskNameAdded -= OnFrequentTaskNameAdded;
                    errorCts?.Dispose();
                }

                disposed = true;
            }
        }

        private void OnFrequentTaskNameAdded(object? sender, string taskName)
        {
            if (string.IsNullOrWhiteSpace(taskName))
            {
                return;
            }

            var trimmed = taskName.Trim();
            if (FrequentTaskNames.Any(t => string.Equals(t, trimmed, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }

            if (Application.Current?.Dispatcher is { } dispatcher && !dispatcher.CheckAccess())
            {
                dispatcher.Invoke(() =>
                {
                    if (!FrequentTaskNames.Any(t => string.Equals(t, trimmed, StringComparison.OrdinalIgnoreCase)))
                    {
                        FrequentTaskNames.Add(trimmed);
                    }
                });
            }
            else
            {
                FrequentTaskNames.Add(trimmed);
            }
        }

        private async Task StartTrackingAsync(TimeEntry timeEntry)
        {
            await service.PostTimeEntryAsync(timeEntry);
        }

        private void ShowTemporaryError(string message)
        {
            // 既存のタイマーがあればキャンセル
            errorCts?.Cancel();
            errorCts = new CancellationTokenSource();
            NotificationMessage = message;
        }
    }
}