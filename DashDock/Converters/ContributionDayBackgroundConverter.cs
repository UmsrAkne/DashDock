using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using DashDock.Models;

namespace DashDock.Converters
{
    /// <summary>
    ///     草のレベルと日付から背景色を決定するコンバーター
    /// </summary>
    public class ContributionDayBackgroundConverter : IValueConverter
    {
        // GitHub標準カラー
        private readonly static Brush Level0Brush =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString("#777777"));

        private readonly static Brush Level1Brush =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9BE9A8"));

        private readonly static Brush Level2Brush =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString("#40C463"));

        private readonly static Brush Level3Brush =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString("#30A14E"));

        private readonly static Brush Level4Brush =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString("#216E39"));

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not ContributionDay day)
            {
                return Brushes.Transparent;
            }

            // まだ来ていない未来の日
            if (day.Date.Date > DateTime.Today)
            {
                return Brushes.Transparent;
            }

            return day.Level switch
            {
                1 => Level1Brush,
                2 => Level2Brush,
                3 => Level3Brush,
                4 => Level4Brush,
                _ => Level0Brush, // 過去〜今日のコミットなし
            };
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}