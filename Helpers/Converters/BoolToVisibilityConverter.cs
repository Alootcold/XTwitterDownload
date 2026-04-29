using System;
using Microsoft.UI.Xaml.Data;

namespace XTwitterDownload.Helpers.Converters;

public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool boolValue)
        {
            var invert = parameter?.ToString()?.ToLower() == "invert";
            var isVisible = invert ? !boolValue : boolValue;
            return isVisible ? Microsoft.UI.Xaml.Visibility.Visible : Microsoft.UI.Xaml.Visibility.Collapsed;
        }
        return Microsoft.UI.Xaml.Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        if (value is Microsoft.UI.Xaml.Visibility visibility)
        {
            var invert = parameter?.ToString()?.ToLower() == "invert";
            var isVisible = visibility == Microsoft.UI.Xaml.Visibility.Visible;
            return invert ? !isVisible : isVisible;
        }
        return false;
    }
}