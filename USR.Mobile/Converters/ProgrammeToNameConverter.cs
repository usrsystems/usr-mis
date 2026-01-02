using USR.Mobile.Database;
using System;
using System.Globalization;

namespace USR.Mobile.Converters
{
    public class ProgrammeToNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return "UNDEFINED";

            var val = value.ToString();
            if (!string.IsNullOrEmpty(val))
                return ((Programme)App.Database.GetTableRow("Programme", "Id", val)).Name;

            return "??";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}