using USR.Mobile.Database;
using System;
using System.Globalization;

namespace USR.Mobile.Converters
{
    public class IntBooleanConvertor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                var someValue = (SystemCodeDetail)value; // Convert 'object' to whatever type you are expecting

                if (someValue.Description.Contains("Other"))
                    return true;
                return false;
            }
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Usually unused, but inverse the above logic if needed
            throw new NotImplementedException();
        }
    }
}