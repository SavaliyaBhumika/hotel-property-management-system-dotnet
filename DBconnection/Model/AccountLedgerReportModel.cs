using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class AccountLedgerReportModel
    {
        public string BookID { get; set; }
        public string BookNo { get; set; }
        public string Narration { get; set; }
        public decimal Amt { get; set; }
        public decimal TAX { get; set; }
        public DateTime EntryDate { get; set; }
        public string Status_Term { get; set; }
        public string AccountName { get; set; }
        public decimal DB { get; set; }
        public decimal CR { get; set; }
        public Boolean IsTax { get; set; }
        public Boolean IsCharge { get; set; }
        public Boolean IsPayment { get; set; }
        public string AdjustmentType_Term { get; set; }
        public string AdjustmentBy { get; set; }
        public string UserName { get; set; }
        public string PropertyName { get; set; }
        public string ReservationNo { get; set; }
    }
}
