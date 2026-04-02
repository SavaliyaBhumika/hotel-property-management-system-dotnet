using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class FolioDetailModel
    {
        public string FolioDetailID { get; set; }
        public string FolioID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string RoomID { get; set; }
        public string BookID { get; set; }
        public string BookNo { get; set; }
        public DateTime? EntryDate { get; set; }
        public string Narration { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public string TransactionZone_Term { get; set; }
        public string RefBookID { get; set; }
        public string TransactionType_Term { get; set; }
        public bool? IsVoid { get; set; }
        public bool? IsDiscount { get; set; }
        public bool? IsOverride { get; set; }
        public string Note { get; set; }
        public decimal? Amt { get; set; }
        public decimal? TAX { get; set; }
        public decimal? Balance { get; set; }
        public Int64 SeqNo { get; set; }
        public bool? IsActive { get; set; }
    }
}
