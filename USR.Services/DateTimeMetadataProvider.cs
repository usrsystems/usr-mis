using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Services
{
    public class DateTimeMetadataProvider : IDisplayMetadataProvider
    {
        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            if (context.Key.ModelType == typeof(DateTime) || context.Key.ModelType == typeof(DateTime?))
            {
                context.DisplayMetadata.DisplayFormatString = "{0:yyyy-MM-dd}";
                context.DisplayMetadata.EditFormatString = "{0:yyyy-MM-dd}";
                context.DisplayMetadata.ConvertEmptyStringToNull = true;
            }
        }
    }
}
