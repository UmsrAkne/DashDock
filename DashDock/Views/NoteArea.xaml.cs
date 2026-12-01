using System.Windows;
using System.Windows.Media.Animation;

namespace DashDock.Views
{
    public partial class NoteArea
    {
        private Storyboard? expandStoryboard;
        private Storyboard? collapseStoryboard;

        public NoteArea()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            expandStoryboard = TryFindResource("ExpandStoryboard") as Storyboard;
            collapseStoryboard = TryFindResource("CollapseStoryboard") as Storyboard;
        }

        private void OnWebViewGotFocus(object sender, RoutedEventArgs e)
        {
            if (expandStoryboard != null)
            {
                expandStoryboard.Begin();
            }
        }

        private void OnWebViewLostFocus(object sender, RoutedEventArgs e)
        {
            if (collapseStoryboard != null)
            {
                collapseStoryboard.Begin();
            }
        }
    }
}