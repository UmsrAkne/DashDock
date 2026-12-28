using DashDock.Services.Memos;
using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class QuickPostAreaViewModel : BindableBase, IToolAreaViewModel
    {
        private readonly IMemosApiClient memosApiClient;

        // キャンセル可能な猶予時間
        private readonly TimeSpan postMemoGracePeriod = TimeSpan.FromSeconds(5);

        private CancellationTokenSource? postMemoCancellation;
        private AsyncDelegateCommand? postMemoCommand;
        private DelegateCommand? cancelPostMemoCommand;
        private bool visible;
        private bool canCancel;
        private bool hasError;
        private string notificationMessage = string.Empty;
        private DelegateCommand? acknowledgeNotificationCommand;
        private string text = string.Empty;

        public QuickPostAreaViewModel(IMemosApiClient memosApiClient)
        {
            this.memosApiClient = memosApiClient;
        }

        public AsyncDelegateCommand PostMemoCommand =>
            postMemoCommand ??= new AsyncDelegateCommand(async () =>
            {
                if (string.IsNullOrWhiteSpace(Text))
                {
                    return;
                }

                using var cancellation = new CancellationTokenSource();
                postMemoCancellation = cancellation;

                try
                {
                    // この待機中にキャンセルできる
                    CanCancel = true;
                    await Task.Delay(postMemoGracePeriod, cancellation.Token);
                    await PostMemo(cancellation.Token);
                    Text = string.Empty;
                }
                catch (OperationCanceledException)
                    when (cancellation.IsCancellationRequested)
                {
                    // キャンセル時は投稿しない
                }
                finally
                {
                    if (ReferenceEquals(postMemoCancellation, cancellation))
                    {
                        postMemoCancellation = null;
                    }

                    CanCancel = false;
                }
            });

        public DelegateCommand CancelPostMemoCommand =>
            cancelPostMemoCommand ??= new (() =>
            {
                postMemoCancellation?.Cancel();
            });

        public string Id { get; set; } = "QuickPostArea";

        public string Header { get; set; } = "Quick Post";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Pen;

        public bool CanExpand { get; set; } = true;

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

        public bool CanCancel { get => canCancel; set => SetProperty(ref canCancel, value); }

        public string Text { get => text; set => SetProperty(ref text, value); }

        public void SetError(string message)
        {
            NotificationMessage = message;
            HasError = true;
        }

        private async Task PostMemo(CancellationToken cancellationToken)
        {
            var content = Text;
            await memosApiClient.CreateMemoAsync(content, cancellationToken: cancellationToken);
        }
    }
}