using DashDock.Utils;

namespace DashDock.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class MainWindowViewModel : BindableBase
    {
        private string title = "Dash Dock";
        private bool isSettingsOpen;
        private IToolAreaViewModel? windowTitleSource;
        private bool isDebugBuild;

        // Xaml プレビューで使用されるコンストラクタ。ユーザーが明示的に呼び出すことはない。
        public MainWindowViewModel()
        {
            Console.WriteLine("Execute: MainWindowViewModel()");

            // プレビューを表示するためにビューモデルを詰め込む。
            ToolAreaViewModels = new List<IToolAreaViewModel>()
            {
                new PointAreaViewModel(),
                new TimeTrackingAreaViewModel(),
                new NoteAreaViewModel(),
                new ImageGalleryAreaViewModel(),
            };
        }

        public MainWindowViewModel(IEnumerable<IToolAreaViewModel> toolAreaViewModels, AppSettings appSettings)
        {
            Console.WriteLine("Execute: MainWindowViewModel(toolAreaViewModels)");

            AppSettings = appSettings;

            var toolAreaViewModelsList = toolAreaViewModels.ToList();
            foreach (var toolAreaViewModel in toolAreaViewModelsList)
            {
                Console.WriteLine(toolAreaViewModel);
            }

            var settingAreaViewModel = toolAreaViewModelsList.FirstOrDefault(x => x is SettingAreaViewModel);
            if (settingAreaViewModel != null)
            {
                SettingAreaViewModel = (SettingAreaViewModel)settingAreaViewModel;
            }

            ToolAreaViewModels = toolAreaViewModelsList.Where(x => x != settingAreaViewModel).ToList();

            WindowTitleSource =
                ToolAreaViewModels.FirstOrDefault(x => x is TimeTrackingAreaViewModel)
                ?? ToolAreaViewModels.First();

            var imageGalleryVm = ToolAreaViewModels.FirstOrDefault(x => x is ImageGalleryAreaViewModel);
            if (imageGalleryVm != null)
            {
                ImageGalleryAreaViewModel = (ImageGalleryAreaViewModel)imageGalleryVm;
            }

            foreach (var appSettingsToolAreaVisibility in appSettings.ToolAreaVisibilities)
            {
                var t = ToolAreaViewModels.FirstOrDefault(v => v.Id == appSettingsToolAreaVisibility.Key);
                if (t != null)
                {
                    t.Visible = appSettingsToolAreaVisibility.Value;
                }
            }

            #if DEBUG
            IsDebugBuild = true;
            #endif
        }

        public string Title { get => title; set => SetProperty(ref title, value); }

        public IReadOnlyList<IToolAreaViewModel> ToolAreaViewModels { get; }

        public SettingAreaViewModel SettingAreaViewModel { get; set; } = new ();

        public ImageGalleryAreaViewModel? ImageGalleryAreaViewModel { get; set; }

        public IToolAreaViewModel? WindowTitleSource
        {
            get => windowTitleSource;
            set => SetProperty(ref windowTitleSource, value);
        }

        public bool IsSettingsOpen
        {
            get => isSettingsOpen;
            set => SetProperty(ref isSettingsOpen, value);
        }

        public DelegateCommand OpenSettingsCommand => new DelegateCommand(() =>
        {
            IsSettingsOpen = !IsSettingsOpen;
        });

        public DelegateCommand SaveVisibilityCommand => new (() =>
        {
            AppSettings.ToolAreaVisibilities = ToolAreaViewModels.ToDictionary(x => x.Id, x => x.Visible);
            AppSettings.Save();
        });

        public bool IsDebugBuild { get => isDebugBuild; set => SetProperty(ref isDebugBuild, value); }

        private AppSettings AppSettings { get; set; }
    }
}