using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class RateServicesModel
    {
        public string RateServiceID { get; set; }
        public string RateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ItemID { get; set; }
        public decimal? ItemAmt { get; set; }
        public decimal? GSTAmt { get; set; }
        public int? Qty { get; set; }
        public decimal? TotalAmt { get; set; }
        public string ServiceFrequencyType_Term { get; set; }
        public int SeqNo { get; set; }
        public int? OrderNo { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string PostingFrequencyType_Term { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string RoomTypeID { get; set; }
        public string ItemName { get; set; }

        public bool israteservices { get; set; }
        public decimal? totalAmount { get; set; }
        public string jsonOldData { get; set; }

    }
}
