using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace DBconnection.Model
{
    public class CompanyModel
    {
        [Required(AllowEmptyStrings = false)]
        public string CompanyID { get; set; }

        [Required(AllowEmptyStrings = false)]
        public string CompanyCode { get; set; }

        [Required(ErrorMessage = "Company Name is Required.")]
        public string CompanyName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Display name is Required.")]
        public string DisplayName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Company Type field is Required.")]
        public string OrganizationType_Term { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Business Domain field is Required.")]
        public string BusinessDomain_Term { get; set; }

        public string PrimaryContactID { get; set; }
        public DateTime? DateOfRegistration { get; set; }
        public string CompanyRegistrationNo { get; set; }

        [Required(ErrorMessage = "Status Term is Required.")]
        public string StatusTerm { get; set; }
        public string TANNo { get; set; }
        public string PANNo { get; set; }
        public string GSTNo { get; set; }
        public string LUTCode { get; set; }
        public string HSNCode { get; set; }
        public string CompanyLogo { get; set; }
        public IFormFile LogoFile { get; set; }
        public string Thumbnail { get; set; }

        [Required(ErrorMessage = "Phone Number is Required.")]
        [StringLength(13, MinimumLength = 10)]
        public string Phone1 { get; set; }

        [StringLength(13, MinimumLength = 10)]
        public string Phone2 { get; set; }

        [Required(ErrorMessage = "Company Mobile Number is Required.")]
        [StringLength(13, MinimumLength = 10)]
        public string CompanyMobileNo { get; set; }

        [Required(AllowEmptyStrings = false)]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string Email { get; set; }

        public string CompanyDetail { get; set; }
        public string CompanyTaxNo { get; set; }

        [RegularExpression(@"^http(s)?://([\w-]+.)+[\w-]+(/[\w- ./?%&=])?$", ErrorMessage = "URL start with http://www or https://www")]
        public string WebURL { get; set; }
        public string RegisteredAddressID { get; set; }
        public string OfficeAddressID { get; set; }

        public string TotalStores { get; set; }
        public bool IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string DBName { get; set; }
        public string DBConnectionID { get; set; }
        public string CompanyLogoImagePath { get; set; }

        public string jsonOldData { get; set; }
    }
}
