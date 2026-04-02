using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchRateServiceVM : PaginationModel
    {
        public string RateServiceID { get; set; }
        public string RateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ItemID { get; set; }
    }
}
