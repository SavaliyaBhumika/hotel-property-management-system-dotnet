using System;

namespace DBconnection.Model.ViewModel
{
    public class SearchArrivalVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? ToDaysDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
