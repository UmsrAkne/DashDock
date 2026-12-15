using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class QuickPostAreaViewModel : BindableBase, IToolAreaViewModel
    {
        private bool visible;

        public string Id { get; set; } = "QuickPostArea";

        public string Header { get; set; } = "Quick Post";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Pen;

        public bool CanExpand { get; set; } = true;
    }
}