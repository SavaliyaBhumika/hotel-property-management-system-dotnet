using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchCorporateContractVM :PaginationModel
    {
        public string CorporateContractID { get; set; }
        public string CorporateID { get; set; }
        public string RateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
}
