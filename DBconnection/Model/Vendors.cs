using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class Vendors
    {
        public string VendorID { get; set; }
        public string CompanyID { get; set; }
        public string CompanyName { get; set; }
        public string EMail { get; set; }

        public string MobileNo { get; set; }
        public string AddressID { get; set; }
        public string VendorDetail { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string VendorType_Term { get; set; }
        public string BusinessDomain_Term { get; set; }
        public string Status_Term { get; set; }
        public string LastBusinessDate { get; set; }
        public string TotalBusiness { get; set; }
        public bool IsActive { get; set; }
    }
}
