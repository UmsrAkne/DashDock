using DashDock.Utils;
using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    public class NoteAreaViewModel : BindableBase, IToolAreaViewModel
    {
        private string url = string.Empty;
        private bool visible = true;
        private bool hasError;
        private string notificationMessage = string.Empty;
        private DelegateCommand? acknowledgeNotificationCommand;

        public NoteAreaViewModel()
        {
            // xaml プレビューを表示するために必要。普通にアプリを起動する場合は実行されない。
            Console.WriteLine("[WARN] NoteAreaViewModel() execution!");
            Console.WriteLine(" - 通常、デフォルトコンストラクタは実行されません。DI などで問題が起こっている可能性があります。");
        }

        public NoteAreaViewModel(AppSettings settings)
        {
            Url = settings.NotePageUrl;
        }

        public string Id { get; set; } = "NoteArea";

        public string Header { get; set; } = "Note Area";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Note;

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

        public string Url { get => url; set => SetProperty(ref url, value); }

        public void SetError(string message)
        {
            NotificationMessage = message;
            HasError = true;
        }
    }
}