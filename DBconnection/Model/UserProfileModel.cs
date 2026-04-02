using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
     public class UserProfileModel
    {
        public string UserID { get; set; }

        public string CompanyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public string UserType_Term { get; set; }
        public string EMail { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        [Required(ErrorMessage = "Confirm Password is Required.")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Password and Confirm Password must match.")]
        public string ConfirmPassword { get; set; }
        public string MobileNo { get; set; }
        public string DisplayUserName { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string Status_Term { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string jsonOldData { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        [Required(ErrorMessage = "Password is Required.")]
        public string newPassword { get; set; }
    }
}
