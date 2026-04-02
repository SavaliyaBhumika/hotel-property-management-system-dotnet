using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace DBconnection.Model
{
    public class MemberModel
    {
        public string MemberID { get; set; }
        public string CompanyID { get; set; }
        public string MemberType_Term { get; set; }
        [StringLength(10, ErrorMessage = "Maximum 10 characters")]
        [Required(ErrorMessage = "Title is Required.")]
        public string Title { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "First Name is Required.")]
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        [StringLength(45, ErrorMessage = "Maximum 45 characters")]
        [Required(ErrorMessage = "Last Name is Required.")]
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public DateTime? DOB { get; set; }
        public string Nationality_Term { get; set; }

        [Required(ErrorMessage = "Gender is Required.")]
        public string Gender_Term { get; set; }
        public string Occupation_Term { get; set; }
        public string BloodGroup_Term { get; set; }
        public string MealPreference_Term { get; set; }
        public string Status_Term { get; set; }
        public bool IsDocumentVarified { get; set; }
        public string VarifiedBy { get; set; }
        public DateTime? VarifiedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string PermanentAddressID { get; set; }
        public string BlockReason_Term { get; set; }

        //public IFormFile ProfileImageFile { get; set; }
        public string Thumbnail { get; set; }
        [Required(ErrorMessage = "Contact No. is Required.")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(13, MinimumLength = 10, ErrorMessage = "Maximum 13 characters")]
        [RegularExpression(@"^.{10,}$", ErrorMessage = "Minimum 10 characters required")]
        public string MobileNo { get; set; }
        public string MobileNo2 { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        [Required(ErrorMessage = "EmailID is Required.")]
        public string EMail { get; set; }
        public string LastReservationID { get; set; }
        public string LastPropertyID { get; set; }
        public bool? IsBlock { get; set; }
        public string BlockBy { get; set; }
        public string BlockNote { get; set; }
        public int? TotalReservations { get; set; }
        public int? TotalStay { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int SeqNo { get; set; }
        public bool? IsMobileAppUser { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public string FN_Country { get; set; }
        public string FN_PassportNo { get; set; }
        public DateTime? FN_DateOfIssue { get; set; }
        public DateTime? FN_DateOfExpiry { get; set; }
        public string FN_PlaceOfIssue { get; set; }
        public string FN_VISANo { get; set; }
        public DateTime? FN_VISADateOfIssue { get; set; }
        public DateTime? FN_VISADateOfExpiry { get; set; }
        public string FN_VISAPlaceOfIssue { get; set; }
        public bool FN_IsForeignNational { get; set; }

        public string CompanyName { get; set; }
        public string LocalContactName { get; set; }
        public string LocalContactNo { get; set; }
        public string OldFileName { get; set; }
    }

   
}
