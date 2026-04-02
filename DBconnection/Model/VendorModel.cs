using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class VendorModel
    {
        
        public string VendorID { get; set; }
        public string CompanyID { get; set; }
        [StringLength(267, ErrorMessage = "Maximum 267 characters")]
        [Required(ErrorMessage = "Company Name is Required.")]
        public string CompanyName { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        [Required(ErrorMessage = "Contact Name is Required.")]
        public string ContactName { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        [Required(ErrorMessage = "Email is Required.")]
        public string EMail { get; set; }
        [Required(ErrorMessage = "Contact No. is Required.")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(13, MinimumLength = 10, ErrorMessage = "Maximum 13 characters")]
        [RegularExpression(@"^.{10,}$", ErrorMessage = "Minimum 10 characters required")]
        public string MobileNo { get; set; }
        public string AddressID { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        public string VendorDetail { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        [StringLength(17, ErrorMessage = "Maximum 17 characters")]
        [Required(ErrorMessage = "Grade is Required.")]
        public string VendorType_Term { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "Business Domain is Required.")]
        public string BusinessDomain_Term { get; set; }
        [StringLength(45, ErrorMessage = "Maximum 45 characters")]
        [Required(ErrorMessage = "Status is Required.")]
        public string Status_Term { get; set; }
        public DateTime? LastBusinessDate { get; set; }
        public decimal? TotalBusiness { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int? SeqNo { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        [Required(ErrorMessage = "Payable Acct is Required.")]
        public string PayableAcctID { get; set; }
    }
}
