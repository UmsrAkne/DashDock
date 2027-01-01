namespace DashDock.Models.Memos
{
    public class MemosTag : BindableBase
    {
        private bool isEnabled = true;

        public string Content { get; set; } = string.Empty;

        public bool IsEnabled
        {
            get => isEnabled;
            set => SetProperty(ref isEnabled, value);
        }
    }
}