using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Common.Helpers;

namespace DBconnection.Model.ViewModel
{
    public class MemberViewModel
    {
        public MemberViewModel()
        {
            member = new MemberModel();
            memberAddress = new MemberAddress();
        }

        public MemberModel member { get; set; }
        public MemberAddress memberAddress { get; set; }
    }

    public class MemberAddress
    {
        public string AddressID { get; set; }

        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AddressType_Term { get; set; }

        public string AddressTitle { get; set; }

        [StringLength(320, ErrorMessage = "Maximum 320 characters")]
        public string Add1 { get; set; }

        [StringLength(320, ErrorMessage = "Maximum 320 characters")]
        public string Add2 { get; set; }
        public string LandMark { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string City { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string State { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string Country { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string ZipCode { get; set; }
        public string Phone1 { get; set; }
        public string Lat { get; set; }
        public string Long1 { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int OrderNo { get; set; }
        public bool IsVarified { get; set; }
        public string VarifiedBy { get; set; }
        public DateTime? VarifiedOn { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }

    }
}
