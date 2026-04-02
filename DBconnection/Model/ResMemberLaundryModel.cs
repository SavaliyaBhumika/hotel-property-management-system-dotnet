using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ResMemberLaundryModel
    {
        public string MemberLaundryID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public DateTime? DateOfLaundry { get; set; }
        public string Status_Term { get; set; }
        public DateTime? DateOfReturn { get; set; }
        public int? TotalQty { get; set; }
        public int? MonthlyBalanceDue { get; set; }
        public bool IsComplementory { get; set; }
        public int? ChargableQty { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TAX { get; set; }
        public decimal? Total { get; set; }
        public string BookID { get; set; }
        public string FolioID { get; set; }
        public int SeqNo { get; set; }
        public bool? IsActive { get; set; }
        public TimeSpan? UpdateLog { get; set; }
    }
}
