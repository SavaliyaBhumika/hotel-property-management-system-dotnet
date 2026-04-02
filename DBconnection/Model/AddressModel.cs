using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class AddressModel
    {
       
        public string AddressID { get; set; }
         
        public string CompanyID { get; set; }
        public string PropertyID { get; set; } 
        public string AddressType_Term { get; set; }
         
        public string AddressTitle { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Address field is Required.")] 
        public string Add1 { get; set; } 
        public string Add2 { get; set; }
        public string LandMark { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "City field is Required.")]
        public string City { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "State field is Required.")]
        public string State { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Country field is Required.")]
        public string Country { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Zip code field is Required.")]
        public string ZipCode { get; set; }
        public string Phone1 { get; set; }
        public string Lat { get; set; }
        public string Long1 { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int OrderNo { get; set; }
        public bool IsVarified { get; set; }
        public string VarifiedBy { get; set; }
        public DateTime? VarifiedOn { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public bool IsSamePermanentAddress { get; set; }

    }
}
