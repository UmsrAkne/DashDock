using System.Windows.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.Input;
using DashDock.Models.Memos;
using DashDock.Services.Memos;
using DashDock.Utils;
using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    public class ImageGalleryAreaViewModel : PeriodicTaskAreaViewModelBase, IToolAreaViewModel
    {
        private readonly IMemosApiClient? memosApiClient;
        private readonly LocalImageCacheService? localImageCacheService;
        private readonly DispatcherTimer dispatcherTimer;
        private string? imagePath;
        private AsyncRelayCommand? initializeAsyncCommand;
        private bool visible = true;
        private DateTime nextFetchTime;
        private TimeSpan remainingTimeToRefresh;
        private double refreshProgress;
        private GradientBrush progressBarBrush = new LinearGradientBrush(
            new GradientStopCollection(
                new[]
                {
                    new GradientStop(Colors.LightSkyBlue, 0),
                    new GradientStop(Colors.LightSkyBlue, 1.0),
                }));

        public ImageGalleryAreaViewModel()
        {
            // XAML プレビュー用
            dispatcherTimer = new DispatcherTimer();
        }

        public ImageGalleryAreaViewModel(IMemosApiClient memosApiClient, LocalImageCacheService localImageCacheService)
        {
            this.memosApiClient = memosApiClient;
            this.localImageCacheService = localImageCacheService;
            dispatcherTimer = new DispatcherTimer();
            dispatcherTimer.Interval = TimeSpan.FromMinutes(1);
            dispatcherTimer.Tick += OnTick;
            dispatcherTimer.Start();
            nextFetchTime = DateTime.Now + TimeSpan.FromSeconds(RefreshMaxSeconds);
            UpdateRemainingTime();
        }

        public string Id { get; set; } = "ImageGalleryArea";

        public string Header { get; set; } = "Image Gallery";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Image;

        public bool CanExpand { get; set; } = true;

        public string? ImagePath
        {
            get => imagePath;
            set => SetProperty(ref imagePath, value);
        }

        public double RefreshProgress
        {
            get => refreshProgress;
            set => SetProperty(ref refreshProgress, value);
        }

        public TimeSpan RemainingTimeToRefresh
        {
            get => remainingTimeToRefresh;
            set => SetProperty(ref remainingTimeToRefresh, value);
        }

        public double RefreshMaxSeconds { get; } = 3600;

        public GradientBrush ProgressBarBrush
        {
            get => progressBarBrush;
            set => SetProperty(ref progressBarBrush, value);
        }

        public AsyncRelayCommand InitializeAsyncCommand =>
            initializeAsyncCommand ??= new AsyncRelayCommand(async () =>
            {
                await StartPeriodicTaskAsync();
            });

        protected override TimeSpan Interval { get; } = TimeSpan.FromHours(1);

        private Dictionary<string, AttachmentDto> DisplayHistory { get; set; } = new ();

        protected override async Task FetchAsync(CancellationToken token)
        {
            if (memosApiClient == null || localImageCacheService == null)
            {
                return;
            }

            try
            {
                // すべて表示済みなら履歴をリセット
                if (DisplayHistory.All(x => x.Value.AlreadyDisplay))
                {
                    foreach (var value in DisplayHistory.Select(v => v.Value))
                    {
                        value.AlreadyDisplay = false;
                    }
                }

                nextFetchTime = DateTime.Now.AddSeconds(RefreshMaxSeconds);
                var response = await memosApiClient.GetImageAttachmentsAsync(cancellationToken: token);

                foreach (var responseAttachment in response.Attachments)
                {
                    DisplayHistory.TryAdd(responseAttachment.Name, responseAttachment);
                }

                var list = DisplayHistory.Where(i => !i.Value.AlreadyDisplay)
                    .Select(i => i.Value)
                    .ToList();

                if (list.Count == 0)
                {
                    return;
                }

                var index = Random.Shared.Next(list.Count);
                var attachment = list[index];

                if (!localImageCacheService.ExistsLocalImage(attachment))
                {
                    var bytes = await memosApiClient.DownloadAttachmentBytesAsync(attachment, token);
                    await localImageCacheService.SaveLocalImageAsync(attachment, bytes);
                }

                var localPath = localImageCacheService.GetLocalImagePath(attachment);
                ImagePath = localPath;

                var dominantColor = await ImageColorAnalyzer.CalculateDominantColorFromFileAsync(localPath);

                // 左右端用の色を作成
                var sideColor = Color.FromArgb(
                    (byte)(dominantColor.A * 0.8),
                    (byte)(dominantColor.R * 0.8),
                    (byte)(dominantColor.G * 0.8),
                    (byte)(dominantColor.B * 0.8));

                // 水平方向（左端 0.0 → 中心 0.5 → 右端 1.0）のグラデーションブラシを作成
                var gradientBrush = new LinearGradientBrush
                {
                    StartPoint = new (0, 0.5),
                    EndPoint = new (1, 0.5),
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(sideColor, 0.0),
                        new GradientStop(dominantColor, 0.5),
                        new GradientStop(sideColor, 1.0),
                    },
                };

                // UIスレッド外でも安全に扱え、パフォーマンスを向上させるためにFreeze
                gradientBrush.Freeze();
                ProgressBarBrush = gradientBrush;

                attachment.AlreadyDisplay = true;
            }
            catch (OperationCanceledException)
            {
                // 正常停止
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] ImageGalleryAreaViewModel.FetchAsync failed: {ex.Message}");
            }
        }

        private void OnTick(object? sender, EventArgs e)
        {
            UpdateRemainingTime();
        }

        private void UpdateRemainingTime()
        {
            var t = nextFetchTime - DateTime.Now;
            if (t > TimeSpan.Zero)
            {
                RemainingTimeToRefresh = t;
                RefreshProgress = t.TotalSeconds;
            }
            else
            {
                RemainingTimeToRefresh = TimeSpan.Zero;
            }
        }
    }
}