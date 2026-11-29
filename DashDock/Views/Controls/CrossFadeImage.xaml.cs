using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace DashDock.Views.Controls
{
    public partial class CrossFadeImage : UserControl
    {
        public readonly static DependencyProperty SourceProperty =
            DependencyProperty.Register(
                nameof(Source),
                typeof(string),
                typeof(CrossFadeImage),
                new PropertyMetadata(null, OnSourceChanged));

        public readonly static DependencyProperty FadeDurationProperty =
            DependencyProperty.Register(
                nameof(FadeDuration),
                typeof(Duration),
                typeof(CrossFadeImage),
                new PropertyMetadata(new Duration(TimeSpan.FromMilliseconds(800))));

        public readonly static DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(CrossFadeImage),
                new PropertyMetadata(new CornerRadius(0)));

        public readonly static DependencyProperty StretchProperty =
            DependencyProperty.Register(
                nameof(Stretch),
                typeof(Stretch),
                typeof(CrossFadeImage),
                new PropertyMetadata(Stretch.UniformToFill));

        private bool isFrontActive;

        public CrossFadeImage()
        {
            InitializeComponent();
        }

        public string? Source { get => (string?)GetValue(SourceProperty); set => SetValue(SourceProperty, value); }

        public Duration FadeDuration
        {
            get => (Duration)GetValue(FadeDurationProperty);
            set => SetValue(FadeDurationProperty, value);
        }

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public Stretch Stretch { get => (Stretch)GetValue(StretchProperty); set => SetValue(StretchProperty, value); }

        private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CrossFadeImage control)
            {
                control.TransitionTo((string?)e.NewValue);
            }
        }

        private void TransitionTo(string? newPath)
        {
            if (string.IsNullOrEmpty(newPath))
            {
                BorderFront.Background = null;
                BorderBack.Background = null;
                return;
            }

            // 画像の読み込み
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(newPath, UriKind.RelativeOrAbsolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();

            // ImageBrush の生成
            var brush = new ImageBrush(bitmap)
            {
                Stretch = Stretch,
            };

            brush.Freeze();

            var fadeIn = new DoubleAnimation(0.0, 1.0, FadeDuration);
            var fadeOut = new DoubleAnimation(1.0, 0.0, FadeDuration);

            if (isFrontActive)
            {
                BorderBack.Background = brush;
                BorderBack.BeginAnimation(OpacityProperty, fadeIn);
                BorderFront.BeginAnimation(OpacityProperty, fadeOut);
            }
            else
            {
                BorderFront.Background = brush;
                BorderFront.BeginAnimation(OpacityProperty, fadeIn);
                BorderBack.BeginAnimation(OpacityProperty, fadeOut);
            }

            isFrontActive = !isFrontActive;
        }
    }
}