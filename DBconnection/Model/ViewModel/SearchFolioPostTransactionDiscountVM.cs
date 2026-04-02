using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchFolioPostTransactionDiscountVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string BookID { get; set; }
        public decimal DiscountPercentage { get; set; }
        public string DiscountByUserID { get; set; }
        public string DiscountCounterID { get; set; }
        public string DiscountNarration { get; set; }
    }
}
