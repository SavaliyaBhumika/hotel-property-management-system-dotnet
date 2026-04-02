using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchVendorsVM : PaginationModel    {        public string VendorID { get; set; }        public string CompanyID { get; set; }        public string BusinessDomain_Term { get; set; }        public string Status_Term { get; set; }        public string CompanyName { get; set; }    }
}
