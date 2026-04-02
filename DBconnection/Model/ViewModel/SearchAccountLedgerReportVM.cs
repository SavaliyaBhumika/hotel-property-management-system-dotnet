using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SearchAccountLedgerReportVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string CounterID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string AcctID { get; set; }
        public string UserID { get; set; }
        public string FolioID { get; set; }
        public string ItemID { get; set; }
    }
}
