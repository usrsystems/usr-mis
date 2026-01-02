using System;

namespace USR.Mobile.Converters
{
    public static class DateFormatter
    {
        public static string ToSQLiteDateTimeString(DateTime dateTime)
        {
            return dateTime.ToString("s");
        }

        public static string ToEnDateTimeString(string dateTime)
        {
            string format = "yyyy-MM-dd HH:mm:ss";
            return Convert.ToDateTime(dateTime).ToString(format);
        }
    }
}