using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ReservationMemberModel : PaginationModel
    {
        public string ResMemberID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; } 
        public string ReservationNo { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string PermanentAddressID { get; set; }
        public string PresentAddressID { get; set; }
        public string DisplayName { get; set; }
        public string MobileNo { get; set; }
        public string EMail { get; set; }
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public string CompanyIDDocument { get; set; }
        public string LocalContactName { get; set; }
        public string LocalContactNo { get; set; }
        public string RoomID { get; set; }
        public string RoomNo { get; set; }
        public string SharingMemberID1 { get; set; }
        public string SharingMemberID2 { get; set; }
        public string RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public string ModeOfPayment_Term { get; set; }
        public string Status_Term { get; set; }
        public string FolioID { get; set; }
        public decimal? FolioBalance { get; set; }
        public string CorporateID { get; set; }
        public string CorporateFolioID { get; set; }
        public bool? IsDirectBill { get; set; }
        public int SeqNo { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public string MemBankDetailID { get; set; }
    }
}
