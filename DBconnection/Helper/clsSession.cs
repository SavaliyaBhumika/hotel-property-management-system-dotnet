using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Common.Helpers;
using DBconnection.Model;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;


namespace DBconnection.Helpers
{
    public static class clsSession
    {

        public static void SetUserSession(this ISession session, LoginResultVM input)
        {
            if (input != null)
            {
                session.SetString("token", input.Access_Token);
                session.SetString("companyid", input.CompanyID);
                session.SetString("userid", input.UserID);
                session.SetString("username", input.UserName);
                session.SetString("displayusername", input.DisplayUserName);
                session.SetString("designation_term", input.Designation_Term);
                session.SetString("IsCompanyAdmin", input.IsCompanyAdmin.ToString());

            }
        }
        public static void SetPropertyId(this ISession session, string input)
        {
            if (input != null)
            {
                session.SetString("PropertyId", input);
            }
        }

        public static string getAuthrizationToken(this ISession session)
        {
            return session.GetString("token");
        }

        public static string getCompanyID(this ISession session)
        {
            return session.GetString("companyid");
        }
        public static string getUserID(this ISession session)
        {
            return session.GetString("userid");
        }
        public static string getUserName(this ISession session)
        {
            return session.GetString("username");
        }
        public static string getDisplayUserName(this ISession session)
        {
            return session.GetString("displayusername");
        }
        public static string getDesignationTerm(this ISession session)
        {
            return session.GetString("designation_term");
        }

        public static string getPropertyId(this ISession session)
        {
            return session.GetString("PropertyId");
        }
        public static void removePropertyId(this ISession session)
        {
            session.Remove("PropertyId");
        }
        //public static string getUserRight(this ISession session)
        //{
        //    return session.GetString("UserRight");
        //}

        public static void clearAllSession(this ISession session)
        {
            session.Clear();
        }

        public static void SetRefreshTokenWithRole(this ISession session, RefreshTokenResult input)
        {
            if (input != null)
            {
                session.SetString("token", input.Token);
                session.SetString("roles", input.Roles);
                session.SetString("propertyname", input.PropertyName);
            }
        }

        public static string getPropertyName(this ISession session)
        {
            return session.GetString("propertyname");
        }
        public static void removePropertyName(this ISession session)
        {
            session.Remove("propertyname");
        }

        public static string getUserCompanyAdmin(this ISession session)
        {
            return session.GetString("IsCompanyAdmin");
        }
    }
}
