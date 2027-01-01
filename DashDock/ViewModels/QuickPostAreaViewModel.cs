using System.Collections.ObjectModel;
using DashDock.Models.Memos;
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
        private DelegateCommand? addTagCommand;
        private DelegateCommand<string>? removeTagCommand;
        private DelegateCommand<MemosTag>? toggleTagCommand;
        private bool visible;
        private bool canCancel;
        private bool hasError;
        private string notificationMessage = string.Empty;
        private DelegateCommand? acknowledgeNotificationCommand;
        private string text = string.Empty;
        private string inputTag = string.Empty;

        public QuickPostAreaViewModel(IMemosApiClient memosApiClient, TimeSpan? postMemoGracePeriod = null)
        {
            this.memosApiClient = memosApiClient;
            if (postMemoGracePeriod.HasValue)
            {
                this.postMemoGracePeriod = postMemoGracePeriod.Value;
            }
        }

        public ObservableCollection<MemosTag> Tags { get; } = new ();

        public string InputTag
        {
            get => inputTag;
            set
            {
                if (SetProperty(ref inputTag, value))
                {
                    addTagCommand?.RaiseCanExecuteChanged();
                }
            }
        }

        public DelegateCommand AddTagCommand =>
            addTagCommand ??= new DelegateCommand(AddTag, () => !string.IsNullOrWhiteSpace(InputTag))
                .ObservesProperty(() => InputTag);

        public DelegateCommand<string> RemoveTagCommand =>
            removeTagCommand ??= new DelegateCommand<string>(tag =>
            {
                var target = Tags.FirstOrDefault(t => t.Content == tag);

                if (target != null)
                {
                    Tags.Remove(target);
                }
            });

        public DelegateCommand<MemosTag> ToggleTagCommand =>
            toggleTagCommand ??= new DelegateCommand<MemosTag>(tag =>
            {
                if (tag != null)
                {
                    tag.IsEnabled = !tag.IsEnabled;
                }
            });

        public AsyncDelegateCommand PostMemoCommand =>
            postMemoCommand ??= new AsyncDelegateCommand(async () =>
            {
                if (!string.IsNullOrWhiteSpace(InputTag))
                {
                    AddTag();
                }

                if (string.IsNullOrWhiteSpace(Text) && !Tags.Any(t => t.IsEnabled))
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

        private void AddTag()
        {
            var tag = InputTag.Trim();
            var memosTag = new MemosTag() { Content = tag, IsEnabled = true, };
            if (string.IsNullOrWhiteSpace(tag))
            {
                return;
            }

            if (Tags.FirstOrDefault(t => t.Content == memosTag.Content) == null)
            {
                Tags.Add(memosTag);
            }

            InputTag = string.Empty;
        }

        private async Task PostMemo(CancellationToken cancellationToken)
        {
            var enabledTags = Tags.Where(t => t.IsEnabled).ToList();
            var tagString = enabledTags.Count > 0
                ? string.Join(" ", enabledTags.Select(t => t.Content.StartsWith("#") ? t.Content : $"#{t.Content}"))
                : string.Empty;

            var content = string.IsNullOrWhiteSpace(Text)
                ? tagString
                : string.IsNullOrWhiteSpace(tagString)
                    ? Text
                    : $"{Text}\n{tagString}";

            await memosApiClient.CreateMemoAsync(content, cancellationToken: cancellationToken);
        }
    }
}