using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ZomatoClone.Helpers
{
    /// <summary>
    /// Converts an integer count into a WPF Visibility state.
    /// If parameter is 'Empty', it returns Visible when count is 0.
    /// If parameter is 'NotEmpty', it returns Visible when count is greater than 0.
    /// </summary>
    public class IntToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                string mode = parameter as string;
                if (string.Equals(mode, "Empty", StringComparison.OrdinalIgnoreCase))
                {
                    return count == 0 ? Visibility.Visible : Visibility.Collapsed;
                }
                if (string.Equals(mode, "NotEmpty", StringComparison.OrdinalIgnoreCase))
                {
                    return count > 0 ? Visibility.Visible : Visibility.Collapsed;
                }
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
