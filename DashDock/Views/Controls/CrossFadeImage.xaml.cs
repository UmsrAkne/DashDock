using System.Windows;
using System.Windows.Controls;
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
                imageFront.Source = null;
                imageBack.Source = null;
                return;
            }

            // 画像の読み込み（ファイルロック防止と描画パフォーマンス向上のためFreeze）
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(newPath, UriKind.RelativeOrAbsolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();

            var fadeIn = new DoubleAnimation(0.0, 1.0, FadeDuration);
            var fadeOut = new DoubleAnimation(1.0, 0.0, FadeDuration);

            if (isFrontActive)
            {
                // front から back へフェード
                imageBack.Source = bitmap;
                imageBack.BeginAnimation(OpacityProperty, fadeIn);
                imageFront.BeginAnimation(OpacityProperty, fadeOut);
            }
            else
            {
                // back から front へフェード
                imageFront.Source = bitmap;
                imageFront.BeginAnimation(OpacityProperty, fadeIn);
                imageBack.BeginAnimation(OpacityProperty, fadeOut);
            }

            isFrontActive = !isFrontActive;
        }
    }
}