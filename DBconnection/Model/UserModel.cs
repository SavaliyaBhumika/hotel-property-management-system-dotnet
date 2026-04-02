using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class UserModel
    {
        public string UserID { get; set; }
       
        public string CompanyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        [Required(ErrorMessage = "User Type is Required.")]
        // [Required(AllowEmptyStrings = false)]
        public string UserType_Term { get; set; }
         
        [Required(AllowEmptyStrings = false, ErrorMessage = "EMail is Required.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string EMail { get; set; }
        public string UserName { get; set; }

    //    [Required(AllowEmptyStrings = false)]
        public string Password { get; set; }
        [Required(ErrorMessage = "Confirm Password is Required.")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Password and Confirm Password must match.")]
        public string ConfirmPassword { get; set; }
        public string MobileNo { get; set; }
        public bool? IsDefault { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? NextPasswordExpiredOn { get; set; }
        public string DisplayUserName { get; set; }
        public string ProfileImage { get; set; }
        public string DefaultPropertyID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string Status_Term { get; set; }
        public bool? IsActive { get; set; }        
        public DateTime? UpdateLog { get; set; }
        public string jsonOldData { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }

    }
}
