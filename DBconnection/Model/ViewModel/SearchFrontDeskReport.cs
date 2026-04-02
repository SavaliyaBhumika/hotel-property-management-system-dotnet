using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchFrontDeskReport
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string MOPAcctID { get; set; }
        public string RoomTypeID { get; set; }
        public string BedType { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string DepositID { get; set; }
        public string MOPType_Term { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string FolioID { get; set; }
        public string ItemID { get; set; }
        public string InvoiceID { get; set; }
        public string AcctID { get; set; }

    }
}
