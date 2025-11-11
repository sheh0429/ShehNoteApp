using System.Globalization;

namespace ShehNoteApp.Converters
{
    public class CountToVisibilityConverter : IValueConverter
    {
        // This converter turns a list count into a boolean (true/false)
        // If "Invert" parameter is used, it flips the result.

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isInverted = parameter as string == "Invert";
            bool isVisible = (int)value > 0;

            return isInverted ? !isVisible : isVisible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}