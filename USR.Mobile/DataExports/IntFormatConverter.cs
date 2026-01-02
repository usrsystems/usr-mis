using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.DataExports
{
   public class IntFormatConverter : JsonConverter
    {
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (objectType == typeof(int))
            {
                return Convert.ToInt32(reader.Value.ToString().Replace(".", string.Empty));
            }

            return reader.Value;
        }

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(int);
        }
    }
}

