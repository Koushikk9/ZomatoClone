using System;
using System.Globalization;
using System.Windows.Data;

namespace ZomatoClone.Helpers
{
    /// <summary>
    /// Converts a numeric rating (e.g., 4.8) into a beautifully formatted string with star glyphs (e.g., "⭐ 4.8").
    /// Solves the problem of formatting complex or styled strings during XAML binding.
    /// </summary>
    public class RatingToStarsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double rating)
            {
                return $"⭐ {rating:F1}";
            }
            if (value is float floatRating)
            {
                return $"⭐ {floatRating:F1}";
            }
            return "⭐ 0.0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("Rating conversion is one-way only.");
        }
    }
}
