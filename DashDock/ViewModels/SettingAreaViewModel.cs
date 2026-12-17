using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    public class SettingAreaViewModel : BindableBase, IToolAreaViewModel
    {
        private bool visible;
        private bool hasError;
        private string notificationMessage = string.Empty;
        private DelegateCommand? acknowledgeNotificationCommand;

        public string Id { get; set; } = "SettingArea";

        public string Header { get; set; } = "Setting Area";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Settings;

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

        public void SetError(string message)
        {
            NotificationMessage = message;
            HasError = true;
        }
    }
}