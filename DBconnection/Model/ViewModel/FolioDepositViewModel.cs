using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class FolioDepositViewModel
    {
        public string BookID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string CounterID { get; set; }
        public string FolioID { get; set; }
        public string MemberID { get; set; }
        public decimal Amt { get; set; }
        public string UserID { get; set; }
        public string PaymentAcctID { get; set; }
        public string MOP_Term { get; set; }
    }
}
