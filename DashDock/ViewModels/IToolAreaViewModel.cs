using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    public interface IToolAreaViewModel
    {
        // ViewModel を辞書に格納する際のキーとなる文字列
        public string Id { get; set; }

        public string Header { get; set; }

        public bool Visible { get; set; }

        public PackIconKind IconKind { get; set; }

        public bool CanExpand { get; set; }
    }
}