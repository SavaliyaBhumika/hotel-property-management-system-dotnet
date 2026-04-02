using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;


namespace Common.Helpers
{
    public static class clsSession
    {
        public static void SetObject(this ISession session, string key, object value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        public static T GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }

        public static string MultiDBConnectionString
        {
            get
            {
                return AppHttpContext.Current.Session.GetObject<string>("MultiDBConnectionString") != null ? AppHttpContext.Current.Session.GetObject<string>("MultiDBConnectionString") : String.Empty;
            }
            set
            {
                AppHttpContext.Current.Session.SetObject("MultiDBConnectionString", value);
            }
        }

   
    }
}
