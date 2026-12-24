using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using DashDock.Models;

namespace DashDock.Converters
{
    /// <summary>
    ///     未来の日の枠線用コンバーター（未来日は薄い枠線を表示）
    /// </summary>
    public class ContributionDayBorderBrushConverter : IValueConverter
    {
        private readonly static Brush FutureBorderBrush =
            new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BBBBBB"));

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is ContributionDay day && day.Date.Date > DateTime.Today)
            {
                return FutureBorderBrush;
            }

            return Brushes.Transparent;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}