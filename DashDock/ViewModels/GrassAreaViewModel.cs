using CommunityToolkit.Mvvm.Input;
using DashDock.Services;
using DashDock.Utils;
using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    public class GrassAreaViewModel : PeriodicTaskAreaViewModelBase, IToolAreaViewModel
    {
        private readonly IGitHubContributionService gitHubContributionService;
        private AsyncRelayCommand? initializeAsyncCommand;
        private string githubUserName;

        public GrassAreaViewModel(IGitHubContributionService gitHubContributionService, AppSettings settings)
        {
            this.gitHubContributionService = gitHubContributionService;
            githubUserName = settings.GithubUserName;
        }

        public string Id { get; set; } = "GrassArea";

        public string Header { get; set; } = "GrassArea";

        public bool Visible { get; set; }

        public PackIconKind IconKind { get; set; } = PackIconKind.Grass;

        public bool CanExpand { get; set; }

        public bool HasError { get; }

        public AsyncRelayCommand InitializeAsyncCommand =>
            initializeAsyncCommand ??= new AsyncRelayCommand(async () =>
            {
                await StartPeriodicTaskAsync();
            });

        protected override TimeSpan Interval { get; } = TimeSpan.FromMinutes(70);

        protected override async Task FetchAsync(CancellationToken token)
        {
            var result =
            await gitHubContributionService.GetPublicContributionsAsync(githubUserName, token);

            Console.WriteLine(result);
        }
    }
}