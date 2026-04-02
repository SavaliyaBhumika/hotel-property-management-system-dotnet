using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CounterloginfoModel
    {
        public string CounterLogID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? LogInDateTime { get; set; }
        public DateTime? LogOutDateTime { get; set; }
        public string CounterCloseID { get; set; }
        public decimal OpeningAmt { get; set; }
        public decimal DropAmt { get; set; }
        public decimal TotalReceived { get; set; }
        public decimal TotalPaidOut { get; set; }
        public int SeqNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string CounterNo { get; set; }
        public string Location_Term { get; set; }
    }
}
