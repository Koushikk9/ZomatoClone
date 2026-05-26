using System;
using System.Globalization;
using System.Windows.Data;

namespace ZomatoClone.Helpers
{
    /// <summary>
    /// Compares a string source value to a target parameter string.
    /// Returns true if they match, enabling radio button checks in a list template.
    /// </summary>
    public class StringMatchConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null) return false;
            return string.Equals(value.ToString(), parameter.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked && parameter != null)
            {
                return parameter.ToString();
            }
            return Binding.DoNothing;
        }
    }
}
