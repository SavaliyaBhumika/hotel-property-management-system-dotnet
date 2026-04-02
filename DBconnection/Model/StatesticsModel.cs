using System;

namespace DBconnection.Model
{
    public class StatesticsModel
    {

        public string BookID {get;set;}
        public string BookNo { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string CloseID { get; set; }
        public string DayEndID { get; set; }
        public string PostingAcctID { get; set; }
        public string FolioID { get; set; }
        public string RefBookID { get; set; }
        public string TransactionZone_Term { get; set; }
        public string Status_Term { get; set; }
        public bool? IsPosted { get; set; }
        public bool? IsCharge { get; set; }
        public bool? IsPayment { get; set; }
        public string AdjustmentType_Term { get; set; }
        public string AdjustmentBy { get; set; }
        public string AdjustmentNote { get; set; }
        public DateTime? AdjustmentDate { get; set; }
        public decimal? Amt { get; set; }
        public string Description { get; set; }
        public string Narration { get; set; }
        public string ResPayID { get; set; }
        public DateTime? EntryDate { get; set; }
        public string MOP_Term { get; set; }
        public decimal? TAX { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public string TransactionType_Term { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int? SeqNo { get; set; }
        public bool? IsActive { get; set; }
    }
}
