using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using DashDock.Models;
using DashDock.Services;
using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class TrackingToolAreaViewModel : BindableBase, IToolAreaViewModel
    {
        private readonly ITimeTrackingService service;
        private bool visible;
        private string? selectedTaskName;
        private AsyncRelayCommand? startTrackingCommand;
        private int offsetTimeMinutes;

        public TrackingToolAreaViewModel()
        {
            // xaml プレビューを表示するために必要。普通にアプリを起動する場合は実行されない。
            Console.WriteLine("[WARN] TrackingToolAreaViewModel() execution!");
            Console.WriteLine(" - 通常、デフォルトコンストラクタは実行されません。DI などで問題が起こっている可能性があります。");
            service = new MockTimeTrackingService();
        }

        public TrackingToolAreaViewModel(ITimeTrackingService service)
        {
            Console.WriteLine("TrackingToolAreaViewModel created");

            this.service = service;
            this.service = service;
            Console.WriteLine($"injected service: {service}");
            FrequentTaskNames = new ObservableCollection<string>(service.GetFrequentTaskNames());
            SelectedTaskName = FrequentTaskNames.FirstOrDefault();
        }

        public ObservableCollection<string> FrequentTaskNames { get; set; } = new ();

        public int OffsetTimeMinutes { get => offsetTimeMinutes; set => SetProperty(ref offsetTimeMinutes, value); }

        public string Id { get; set; } = "TrackingToolArea";

        public string Header { get; set; } = "TrackingToolArea";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Stopwatch;

        public bool CanExpand { get; set; }

        public string? SelectedTaskName
        {
            get => selectedTaskName;
            set => SetProperty(ref selectedTaskName, value);
        }

        public AsyncRelayCommand StartTrackingAsyncCommand =>
            startTrackingCommand ??= new AsyncRelayCommand(async () =>
            {
                if (string.IsNullOrEmpty(SelectedTaskName))
                {
                    return;
                }

                var entry = new TimeEntry
                {
                    StartTime = DateTime.Now,
                    EndTime = default,
                    Description = SelectedTaskName,
                    StartOffset = TimeSpan.FromMinutes(OffsetTimeMinutes),
                };

                await StartTrackingAsync(entry);

                OffsetTimeMinutes = 0;
            });

        private async Task StartTrackingAsync(TimeEntry timeEntry)
        {
            await service.PostTimeEntryAsync(timeEntry);
        }
    }
}