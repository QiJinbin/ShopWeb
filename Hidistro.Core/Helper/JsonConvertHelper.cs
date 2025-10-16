namespace Hidistro.Core.Helper
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Runtime.CompilerServices;

    public static class JsonConvertHelper
    {
        public static bool IsList<T>(this string Json)
        {
            bool flag2;
            if ((Json == null) || Json.Equals(""))
            {
                flag2 = false;
            }
            else
            {
                try
                {
                    JsonConvert.DeserializeObject<List<T>>(Json);
                    flag2 = true;
                }
                catch
                {
                    flag2 = false;
                }
            }
            return flag2;
        }

        public static bool IsObject<T>(this string Json)
        {
            bool flag2;
            if ((Json == null) || Json.Equals(""))
            {
                flag2 = false;
            }
            else
            {
                try
                {
                    JsonConvert.DeserializeObject<T>(Json);
                    flag2 = true;
                }
                catch
                {
                    flag2 = false;
                }
            }
            return flag2;
        }

        public static string ToJson(this object obj)
        {
            IsoDateTimeConverter converter1 = new IsoDateTimeConverter();
            converter1.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            IsoDateTimeConverter converter = converter1;
            JsonConverter[] converters = new JsonConverter[] { converter };
            return JsonConvert.SerializeObject(obj, converters);
        }

        public static List<T> ToList<T>(this string Json) => 
            (Json == null) ? null : JsonConvert.DeserializeObject<List<T>>(Json);

        public static T ToObject<T>(this string Json)
        {
            T local1;
            if (Json != null)
            {
                local1 = JsonConvert.DeserializeObject<T>(Json);
            }
            else
            {
                local1 = default(T);
            }
            return local1;
        }

        public static DataTable ToTable(this string Json) => 
            (Json == null) ? null : JsonConvert.DeserializeObject<DataTable>(Json);
    }
}
