using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class LoginResultVM : LoginModel
    { 
        public string UserID { get; set; } 
        public string CompanyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public string UserType_Term { get; set; }
        public string EMail { get; set; }
        public string MobileNo { get; set; }
        public bool? IsDefault { get; set; }
        public string LastLoginDate { get; set; }
        public string NextPasswordExpiredOn { get; set; }
        public string DisplayUserName { get; set; }
        public string ProfileImage { get; set; }
        public string DefaultPropertyID { get; set; }
        public string CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public int SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string Status_Term { get; set; }
         
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }

        public int ExpiresIn { get; set; }
        public string Access_Token { get; set; }

        public CompanyconfigResultVM companyconfig { get; set; }
        //public string UserRight { get; set; }
        public string Designation_Term { get; set; }
        public string EmployeeID { get; set; }

        public string Roles { get; set; }
        public bool IsCompanyAdmin { get; set; }
    }

    public class TokeModel
    {
        public string UserID { get; set; }
        public string CompanyID { get; set; }
        public string DefaultPropertyID { get; set; } 
        public string UserType_Term { get; set; }
        public string EMail { get; set; }
        public string DisplayUserName { get; set; }
        public string ProfileImage { get; set; }
        public string UserName { get; set; }
        public int? ExpiresIn { get; set; }

        public string Roles { get; set; }
        public string PropertyName { get; set; }
    }

    public class RefreshTokenResult
    {

        public string Token { get; set; }
        public string Roles { get; set; } 
        public string PropertyName { get; set; }
    }
}
