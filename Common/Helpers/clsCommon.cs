using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Data;
using System.Security.Cryptography;
using System.Globalization;
using System.Text.RegularExpressions;
using System.IO.Compression;
using System.Drawing;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Http;

namespace Common.Helpers
{
    public static class clsCommon
    {
        public static string MainConnectionString = "";
        public static string GetLogInUserId(ClaimsIdentity identity)
        {
            // Gets list of claims.
            IEnumerable<Claim> claim = identity.Claims;

            // Gets name from claims.
            var logInUserIDClaim = claim.Where(x => x.Type == "UserID")
                .FirstOrDefault();

            return Convert.ToString(logInUserIDClaim.Value);

        }

        public static string GetCompanyId(ClaimsIdentity identity)
        {
            // Gets list of claims.
            IEnumerable<Claim> claim = identity.Claims;

            // Gets name from claims.
            var logInCompanyIDClaim = claim.Where(x => x.Type == "CompanyID")
                .FirstOrDefault();

            return Convert.ToString(logInCompanyIDClaim.Value);
        }


        public static string GetPropertyId(ClaimsIdentity identity)
        {
            // Gets list of claims.
            IEnumerable<Claim> claim = identity.Claims;

            // Gets name from claims.
            var propertyIDClaim = claim.Where(x => x.Type == "PropertyID")
                .FirstOrDefault();

            return (propertyIDClaim != null ? Convert.ToString(propertyIDClaim.Value) : null);

        }
        public static string GetRoleIds(ClaimsIdentity identity)
        {
            // Gets list of claims.
            IEnumerable<Claim> claim = identity.Claims;

            // Gets name from claims.
            var logInRolesClaim = claim.Where(x => x.Type == "Roles")
                .FirstOrDefault();

            return Convert.ToString(logInRolesClaim.Value);
        }

        public static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[] attributes =
                (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length > 0)
                return attributes[0].Description;
            else
                return value.ToString();
        }


        public static DateTime GetUTCDateTime()
        {
            return DateTime.UtcNow;
        }

        public static string AppendTimeStampToFile(this string fileName)
        {
            string newFileName = "";
            newFileName = string.Concat(
                Path.GetFileNameWithoutExtension(fileName),
                GetUTCDateTime().ToString("yyyyMMddHHmmssfff"),
                Path.GetExtension(fileName)
                ).Replace(' ', '_');

            return newFileName;
        }

        public static List<T> ConvertDataTableToList<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        private static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                    {
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    }
                    else
                    {
                        continue;
                    }
                }
            }
            return obj;
        }

        #region Thumb Image

        public static void GenerateThumbImage(int width, int height, Stream streamImg, string saveFilePath)
        {
            Bitmap sourceImage = new Bitmap(streamImg);
            using (Bitmap bitmap = new Bitmap(width, height))
            {
                bitmap.SetResolution(sourceImage.HorizontalResolution, sourceImage.VerticalResolution);
                using (Graphics objGraphics = Graphics.FromImage(bitmap))
                {
                    // Set the graphic format for better result cropping   
                    objGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    objGraphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    objGraphics.DrawImage(sourceImage, 0, 0, width, height);

                    // Save the file path, note we use png format to support png file   
                    bitmap.Save(saveFilePath);
                }
            }
        }

        #endregion Thumb Image

        public static List<SelectListItem> GetNameTitleSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Mr.", Value = "Mr."},
                new SelectListItem {  Text = "Mrs.", Value = "Mrs."},
                new SelectListItem {  Text = "Ms.", Value = "Ms."},
            };
        }

        public static List<SelectListItem> GetSalesTypeSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Created", Value = "Created"},
                new SelectListItem {  Text = "Contacted", Value = "Contacted"},
                new SelectListItem {  Text = "Property Visit", Value = "Property Visit"},
                new SelectListItem {  Text = "Win", Value = "Win"},
                new SelectListItem {  Text = "Cancelled", Value = "Cancelled"},
            };
        }

        public static List<SelectListItem> GetSourceOfBusinesssSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Facebook", Value = "Facebook"},
                new SelectListItem {  Text = "LinkedIn", Value = "LinkedIn"},
                new SelectListItem {  Text = "Google Ads", Value = "Google Ads"},
                new SelectListItem {  Text = "Website", Value = "Website"},
                new SelectListItem {  Text = "City Hoardings", Value = "City Hoardings"},
                new SelectListItem {  Text = "Member Reference", Value = "Member Reference"},
                new SelectListItem {  Text = "Employee Reference", Value = "Employee Reference"},
            };
        }

        public static List<SelectListItem> GetMemberTypeSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Member", Value = "Member"},
                new SelectListItem {  Text = "Employee", Value = "Employee"},
                new SelectListItem {  Text = "Corporate", Value = "Corporate"},
                new SelectListItem {  Text = "Student", Value = "Student"},
            };
        }

        public static List<SelectListItem> GetOccupationTypeSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Job", Value = "Job"},
                new SelectListItem {  Text = "Business", Value = "Business"},
                new SelectListItem {  Text = "Study", Value = "Study"},
                new SelectListItem {  Text = "Tourist", Value = "Tourist"},
            };
        }

        public static List<SelectListItem> GetMealPreferenceListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Vegetarian", Value = "Vegetarian"},
                new SelectListItem {  Text = "Non-Vegetarian", Value = "Non-Vegetarian"},
                new SelectListItem {  Text = "Eggitarian", Value = "Eggitarian"},
            };
        }

        public static List<SelectListItem> GetStatusListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "CheckIn", Value = "CheckIn"},
                new SelectListItem {  Text = "CheckOut", Value = "CheckOut"},
                new SelectListItem {  Text = "Booked", Value = "Booked"},
            };
        }

        public static List<SelectListItem> GetForeginCountryListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "India", Value = "India"},
            };
        }

        public static List<SelectListItem> GetGenderListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Male", Value = "Male"},
                new SelectListItem {  Text = "Female", Value = "Female"},
            };
        }

        public static List<SelectListItem> GetBloodGroupListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "A+", Value = "A+"},
                new SelectListItem {  Text = "B+", Value = "B+"},
                new SelectListItem {  Text = "AB+", Value = "AB+"},
                new SelectListItem {  Text = "O+", Value = "O+"},
                new SelectListItem {  Text = "A-", Value = "A-"},
                new SelectListItem {  Text = "B-", Value = "B-"},
                new SelectListItem {  Text = "AB-", Value = "AB-"},
                new SelectListItem {  Text = "O-", Value = "O-"},
            };
        }

        public static List<SelectListItem> GetNationalityListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Indian", Value = "Indian"},
            };
        }

        public static List<SelectListItem> GetLikeDislikeListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Likes", Value = "Likes"},
                new SelectListItem {  Text = "DisLikes", Value = "DisLikes"},
            };
        }
        public static List<SelectListItem> GetMemberComplainListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Reservation", Value = "Reservation"},
                new SelectListItem {  Text = "Frontdesk", Value = "Frontdesk"},
                new SelectListItem {  Text = "Housekeeping", Value = "Housekeeping"},
                new SelectListItem {  Text = "Food", Value = "Food"},
                new SelectListItem {  Text = "Billing", Value = "Billing"},
                new SelectListItem {  Text = "Services", Value = "Services"},
            };
        }

        public static List<SelectListItem> GetCommentTermListListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Doorman", Value = "Doorman"},
                new SelectListItem {  Text = "Bellman", Value = "Bellman"},
                new SelectListItem {  Text = "Frontdesk", Value = "Frontdesk"},
                new SelectListItem {  Text = "Housekeeping", Value = "Housekeeping"},
                new SelectListItem {  Text = "Food & Beverages", Value = "Food & Beverages"},
                new SelectListItem {  Text = "Restaurant", Value = "Restaurant"},
                new SelectListItem {  Text = "Hotel View", Value = "Hotel View"},
                new SelectListItem {  Text = "Interior", Value = "Interior"},
                new SelectListItem {  Text = "Room Amenities", Value = "Room Amenities"},
            };
        }

        public static List<SelectListItem> GetStatusTermListListSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Bad", Value = "Bad"},
                new SelectListItem {  Text = "Average", Value = "Average"},
                new SelectListItem {  Text = "Good", Value = "Good"},
                new SelectListItem {  Text = "Outstanding", Value = "Outstanding"},
            };
        }


        public static List<SelectListItem> GetTicketCategorySelectListItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Complain", Value = "Complain"},
                new SelectListItem {  Text = "Notice", Value = "Notice"},
                new SelectListItem {  Text = "Feedback", Value = "Feedback"},
            };
        }
        public static List<SelectListItem> GetNoticeTypeTermListItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Checkout", Value = "Checkout"},
                new SelectListItem {  Text = "Extension", Value = "Extension"},
                new SelectListItem {  Text = "MoveRoom", Value = "MoveRoom"},
            };

        }
        public static List<SelectListItem> GetTicketTermSelectListItems()
        {
            return new List<SelectListItem>
            {

                new SelectListItem {  Text = "Member", Value = "Member"},
                new SelectListItem {  Text = "Frontdesk", Value = "Frontdesk"},
                new SelectListItem {  Text = "BackOffice", Value = "BackOffice"},
                new SelectListItem {  Text = "Housekeeping", Value = "Housekeeping"},
                new SelectListItem {  Text = "Sales", Value = "Sales"},
            };
        }

        public static List<SelectListItem> GetNoticeStatusListItems()

        {
           return new List<SelectListItem>
            {  
                new SelectListItem {  Text = "Open", Value = "Open"},
                new SelectListItem {  Text = "Approved", Value = "Approved"},
                new SelectListItem {  Text = "Closed", Value = "Closed"},
            };

        }
        public static List<SelectListItem> GetTicketStatusSelectListItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Open", Value = "Open"},
                new SelectListItem {  Text = "InProgress", Value = "InProgress"},
                new SelectListItem {  Text = "Closed", Value = "Closed"},
            };
        }

        public static List<SelectListItem> GetVendorTypeTermListItems()
        {
            return new List<SelectListItem>
              {
                new SelectListItem {  Text = "A", Value = "A"},
                new SelectListItem {  Text = "A+", Value = "A+"},
                new SelectListItem {  Text = "B", Value = "B"},
                new SelectListItem {  Text = "B+", Value = "B+"},
                new SelectListItem {  Text = "C", Value = "C"},
                new SelectListItem {  Text = "C+", Value = "C+"},
            };
        }
        public static List<SelectListItem> GetTicketPrioritySelectListItems()
        {

             return new List<SelectListItem>
            {
                new SelectListItem {  Text = "High", Value = "High"},
                new SelectListItem {  Text = "Medium", Value = "Medium"},
                new SelectListItem {  Text = "Low", Value = "Low"},
            };
        }

        public static List<SelectListItem> GetVendorBusinessDomainTermItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Housekeeping Supply", Value = "Housekeeping Supply"},
                new SelectListItem {  Text = "Electric Supply", Value = "Electric Supply"},
                new SelectListItem {  Text = "Furniture and Fixtures", Value = "Furniture and Fixtures"},
                new SelectListItem {  Text = "Building Hardware", Value = "Building Hardware"},
                new SelectListItem {  Text = "Plumbing Service", Value = "Plumbing Service"},
                new SelectListItem {  Text = "Electric Service", Value = "Electric Service"},
            };
        }

        public static List<SelectListItem> GetVendorStatusListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Active", Value = "Active"},
                new SelectListItem {  Text = "Blocked", Value = "Blocked"},
                new SelectListItem {  Text = "InActive", Value = "InActive"},
            };
        }

        public static List<SelectListItem> GetPurchaseorderStatusListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Created", Value = "Created"},
                new SelectListItem {  Text = "Approved", Value = "Approved"},
                new SelectListItem {  Text = "Receiving", Value = "Receiving"},
                new SelectListItem {  Text = "Closed", Value = "Closed"},
            };
        }

        public static List<SelectListItem> GetTicketIssueTermSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Accounting", Value = "Accounting"},
                new SelectListItem {  Text = "Frontdesk", Value = "Frontdesk"},
                new SelectListItem {  Text = "Reservation", Value = "Reservation"},
                new SelectListItem {  Text = "Housekeeping", Value = "Housekeeping"},
            };
        }
        public static List<SelectListItem> GetTicketLocationTermSelectListItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Accounting", Value = "Accounting"},
                new SelectListItem {  Text = "Frontdesk", Value = "Frontdesk"},
                new SelectListItem {  Text = "Reservation", Value = "Reservation"},
                new SelectListItem {  Text = "Housekeeping", Value = "Housekeeping"},
                new SelectListItem {  Text = "Food", Value = "Food"},
            };
        }

        public static List<SelectListItem> GetLostFoundStatusItems()
        {

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Pending", Value = "Pending"},
                new SelectListItem {  Text = "Resolved", Value = "Resolved"},
                new SelectListItem {  Text = "Discard", Value = "Discard"},
            };
        }

        public static List<SelectListItem> GetLaundryStatusListItems()
        {
            return new List<SelectListItem>
            {
                new SelectListItem {  Text = "Submit", Value = "Submit"},
                new SelectListItem {  Text = "In Progress", Value = "In Progress"},
                new SelectListItem {  Text = "Return", Value = "Return"},
            };

        }

        public static string ConvertToXML(Type type, object obj)
        {
            MemoryStream Stream = new MemoryStream();
            XmlSerializer xml = new XmlSerializer(type);
            try
            {
                //Serialized object
                xml.Serialize(Stream, obj);
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            Stream.Position = 0;
            StreamReader sr = new StreamReader(Stream);
            string str = sr.ReadToEnd();

            sr.Dispose();
            Stream.Dispose();

            return str;
        }

        public static string ConvertDateInDbDateFormat(DateTime date)
        {
            //return date.ToString("yyyy-MM-dd hh:mm:ss");
            return date.ToString(Constants.DbDateTimeFormat);
        }
        public class CommonStrings
        {
            public const string ErrorMessage = "Oops, Some thing went wrong.";
            public const string NoRecordMessage = "No Record Found.";
            public const string RecordSave = "Record has been saved successfully.";
            public const string RecordUpdate = "Record has been updated successfully.";
            public const string RecordDelete = "Record deleted successfully.";
            public const string RecordMessage = "Record Found.";

        }
    }
}
