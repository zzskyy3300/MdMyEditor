using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MdMyEditor.ViewModels;

public sealed class LevelToMarginConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var level = value is int i ? i : 1;
        var left = Math.Max(0, (level - 1) * 10);
        return new Thickness(left, 2, 4, 2);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}
