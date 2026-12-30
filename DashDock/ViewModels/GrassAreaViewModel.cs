using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using DashDock.Models;
using DashDock.Services;
using DashDock.Utils;
using MaterialDesignThemes.Wpf;

namespace DashDock.ViewModels
{
    public class GrassAreaViewModel : PeriodicTaskAreaViewModelBase, IToolAreaViewModel
    {
        private readonly IGitHubContributionService gitHubContributionService;
        private readonly string githubUserName;
        private ObservableCollection<ContributionDay> currentMonthDays = new ();
        private AsyncRelayCommand? initializeAsyncCommand;
        private bool visible;

        public GrassAreaViewModel(IGitHubContributionService gitHubContributionService, AppSettings settings)
        {
            this.gitHubContributionService = gitHubContributionService;
            githubUserName = settings.GithubUserName;
        }

        public AsyncRelayCommand InitializeAsyncCommand =>
            initializeAsyncCommand ??= new AsyncRelayCommand(async () =>
            {
                await StartPeriodicTaskAsync();
            });

        public ObservableCollection<ContributionDay> CurrentMonthDays
        {
            get => currentMonthDays;
            private set => SetProperty(ref currentMonthDays, value);
        }

        public string Id { get; set; } = "GrassArea";

        public string Header { get; set; } = "GrassArea";

        public bool Visible { get => visible; set => SetProperty(ref visible, value); }

        public PackIconKind IconKind { get; set; } = PackIconKind.Grass;

        public bool CanExpand { get; set; } = true;

        protected override TimeSpan Interval { get; } = TimeSpan.FromMinutes(70);

        /// <summary>
        ///     取得したカレンダーから当月の1日〜末日までのデータを生成します。
        /// </summary>
        /// <param name="calendar">データを入力するカレンダー</param>
        public void UpdateCurrentMonthDays(ContributionCalendar? calendar)
        {
            var now = DateTime.Today;
            var daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
            var allDaysMap = calendar?.Weeks
                                 .SelectMany(w => w.Days)
                                 .ToDictionary(d => d.Date.Date, d => d)
                             ?? new Dictionary<DateTime, ContributionDay>();

            var monthDays = new ObservableCollection<ContributionDay>();

            for (var dayNumber = 1; dayNumber <= daysInMonth; dayNumber++)
            {
                var targetDate = new DateTime(now.Year, now.Month, dayNumber);

                if (allDaysMap.TryGetValue(targetDate, out var day))
                {
                    monthDays.Add(day);
                }
                else
                {
                    // まだ来ていない日、またはAPIに含まれていない日
                    monthDays.Add(new ContributionDay
                    {
                        Date = targetDate,
                        Level = 0,
                        Count = 0,
                    });
                }
            }

            CurrentMonthDays = monthDays;
        }

        protected override async Task FetchAsync(CancellationToken token)
        {
            var result =
                await gitHubContributionService.GetPublicContributionsAsync(githubUserName, token);

            UpdateCurrentMonthDays(result);
        }
    }
}