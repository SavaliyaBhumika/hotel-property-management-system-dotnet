using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class EmployeeModel
    {
        public string EmployeeID { get; set; }
        [Required(ErrorMessage = "Employee Code is Required.")]
        public string EmployeeCode { get; set; }
        [Required(ErrorMessage = "First Name is Required.")]
        public string FName { get; set; }
        public string MName { get; set; }
        [Required(ErrorMessage = "Last Name is Required.")]
        public string LName { get; set; }
        [Required(ErrorMessage = "Display Name is Required.")]
        public string DisplayName { get; set; }
        [Required]
        public string CompanyID { get; set; }
        [Required(AllowEmptyStrings = false)]
        public string DepartmentID { get; set; }
        public bool IsSystemUser { get; set; }
        public string UserID { get; set; }
        [Required(ErrorMessage = "Gender is Required.")]
        public string Gender_Term { get; set; }
        [Required(ErrorMessage = "Designation is Required.")]
        public string Designation_Term { get; set; }
         
        public DateTime? DateOfJoining { get; set; }
          
        public DateTime? DateOfLeaving { get; set; }
        public string Status_Term { get; set; }
        public string BloodGroup_Term { get; set; }
        [Required(ErrorMessage = "This MaritalStatu Required.")]
        public string MaritalStatu_Term { get; set; }
        public string PresentAddressID { get; set; }
        public string PermenantAddressID { get; set; }
        public bool? IsDocumentUploaded { get; set; }
        public bool? IsDocumentVarified { get; set; }
        public DateTime? DocumentVarifiedOn { get; set; }
        public string DocumentVarifiedBy { get; set; }
        public string ReasonForLeaving_Term { get; set; }
        [Required(ErrorMessage = "This Contact No Required.")]
        [StringLength(13, MinimumLength = 10)]
        public string MobileNo { get; set; }
        [Required(ErrorMessage = "This Phone No Required.")]

        [StringLength(13, MinimumLength = 10)]
        public string PhoneNo { get; set; }
        public string ExtNo { get; set; }
        public string EmployementType_Term { get; set; }
        public string ProfilePic { get; set; }
        public IFormFile ProfilePicImg { get; set; }
        public bool IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int SeqNo { get; set; }

        public string DepartmentName { get; set; }
        public int TotalRecords { get; set; }

        public string ProfilePicFullPath { get; set; }
        public string jsonOldData { get; set; }
    }
}
