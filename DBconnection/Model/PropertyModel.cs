using Microsoft.AspNetCore.Http;  //ifromfiel
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class PropertyModel
    {
        public string PropertyID { get; set; }

        [Required(AllowEmptyStrings = false)]
        public string CompanyID { get; set; }
        public int SeqNo { get; set; }

        [Required(ErrorMessage = "Property Code is Required.")]
        public string PropertyCode { get; set; }

        [Required(ErrorMessage = "Property Name is Required.")]
        public string PropertyName { get; set; }

        [Required(ErrorMessage = "Display Name is Required.")]
        public string DisplayName { get; set; }
        public string AddressID { get; set; }
        public string PrimaryContactID { get; set; }

        [StringLength(13, MinimumLength = 10)]
        [Required(ErrorMessage = "Contact No. is Required.")]
        public string PhoneNo1 { get; set; }
        public string PhoneNo2 { get; set; }
        [Required(ErrorMessage = "Contact No. is Required.")]
        [StringLength(13, MinimumLength = 10)]
        public string MobileNo { get; set; }

        [Required(AllowEmptyStrings = false)]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string EMail { get; set; }
        [Required(ErrorMessage = "URL is Required.")]
        [RegularExpression(@"^http(s)?://([\w-]+.)+[\w-]+(/[\w- ./?%&=])?$", ErrorMessage = "URL start with http://www or https://www")]
        public string URL { get; set; }
        [Required(ErrorMessage = "Property Page URL is Required.")]
        [RegularExpression(@"^http(s)?://([\w-]+.)+[\w-]+(/[\w- ./?%&=])?$", ErrorMessage = "PropertyPageURL start with http://www or https://www")]
        public string PropertyPageURL { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public string Status_Term { get; set; }
        public string Logo { get; set; }
        public IFormFile LogoImageFile { get; set; }
        public bool IsDocumentVarified { get; set; }
        public DateTime? VarifiedOn { get; set; }
        public string VarifiedBy { get; set; }
        [Required(ErrorMessage = "This SB Area Required.")]
        [RegularExpression(@"^(?:[1-9][0-9]{3}|[1-9][0-9]{2}|[1-9][0-9]|[0-9])$", ErrorMessage = "SBArea must be a natural number")]
        public int SBArea { get; set; }
        [Required(ErrorMessage = "This Carped Area Required.")]
        [RegularExpression(@"^(?:[1-9][0-9]{3}|[1-9][0-9]{2}|[1-9][0-9]|[0-9])$", ErrorMessage = "CarpedArea must be a natural number")]
        public int CarpedArea { get; set; }
        public int TotalRooms { get; set; }
        public int TotalBeds { get; set; }
        public int TotalOccupancy { get; set; }
        public decimal TotalADR { get; set; }
        public string Thumbnail { get; set; }
        public DateTime? ActivatedOn { get; set; }
        public string ActivatedBy { get; set; }
        public bool? IsActive { get; set; }
        public string DBConnectionID { get; set; }
        public string DBName { get; set; }
        public int OrderNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string Address { get; set; }
        public string Add1 { get; set; }
        public string Add2 { get; set; }

        public DateTime Updatelog { get; set; }
        public string PropertyLogoPath { get; set; }

        public string jsonOldData { get; set; }
    }
}
