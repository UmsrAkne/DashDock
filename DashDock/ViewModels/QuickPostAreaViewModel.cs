using DashDock.Services.Memos;
using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class QuickPostAreaViewModel : BindableBase, IToolAreaViewModel
    {
        private readonly IMemosApiClient memosApiClient;

        private AsyncDelegateCommand? postMemoCommand;
        private bool visible;

        public QuickPostAreaViewModel(IMemosApiClient memosApiClient)
        {
            this.memosApiClient = memosApiClient;
        }

        public AsyncDelegateCommand PostMemoCommand =>
            postMemoCommand ??= new (async () =>
            {
                await PostMemo();
            });

        public string Id { get; set; } = "QuickPostArea";

        public string Header { get; set; } = "Quick Post";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Pen;

        public bool CanExpand { get; set; } = true;

        private async Task PostMemo()
        {
            var content = "testContent";
            await memosApiClient.CreateMemoAsync(content);
        }
    }
}