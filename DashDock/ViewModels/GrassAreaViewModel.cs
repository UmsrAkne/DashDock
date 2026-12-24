using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    public class GrassAreaViewModel : BindableBase, IToolAreaViewModel
    {
        private DelegateCommand? acknowledgeNotificationCommand;

        public string Id { get; set; } = "GrassArea";

        public string Header { get; set; } = "GrassArea";

        public bool Visible { get; set; }

        public PackIconKind IconKind { get; set; } = PackIconKind.Grass;

        public bool CanExpand { get; set; }

        public bool HasError { get; }

        public string NotificationMessage { get; set; } = string.Empty;

        public DelegateCommand AcknowledgeNotificationCommand =>
            acknowledgeNotificationCommand ??= new DelegateCommand(() =>
            {
            });

        public void SetError(string message)
        {
            throw new NotImplementedException();
        }
    }
}