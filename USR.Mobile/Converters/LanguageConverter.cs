
using System;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace USR.Mobile.Converters
{
    public class GenericTranslator
    {
        private LanguageConverter languageConverter = new LanguageConverter();

        public CultureInfo CurrentCulture = Thread.CurrentThread.CurrentUICulture;

        public string Translate(string curString)
        {
            var translated = curString;
            try
            {
                translated = languageConverter.Convert(curString, CurrentCulture).ToString();
            }
            catch (Exception e)
            {
            }
            return translated;
        }
    }

    public class LanguageConverter : IValueConverter
    {
        private const string ResourceId = "USR.Mobile.Translations.AppResources";

        private ResourceManager resmgr = new ResourceManager(ResourceId, typeof(LanguageConverter).GetTypeInfo().Assembly);

        public object Convert(object value, CultureInfo culture)
        {
            if (value == null || resmgr == null)
                return null;
            if (resmgr.GetString(value.ToString(), CultureInfo.CurrentUICulture) == null)
                return value.ToString();

            return resmgr.GetString(value.ToString(), CultureInfo.CurrentUICulture);
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || resmgr == null)
                return null;
            if (resmgr.GetString(value.ToString(), CultureInfo.CurrentUICulture) == null)
                return value.ToString();

            return resmgr.GetString(value.ToString(), CultureInfo.CurrentUICulture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}