using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ZomatoClone.Helpers
{
    /// <summary>
    /// Converts a string into a WPF Visibility state.
    /// If the string is null, empty, or white space, the target element collapses.
    /// Otherwise, it becomes fully visible. This replaces manual UI show/hide events.
    /// </summary>
    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str && !string.IsNullOrWhiteSpace(str))
            {
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
