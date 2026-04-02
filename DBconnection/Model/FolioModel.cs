using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class FolioModel
    {
        public string FolioID { get; set; }
        public string RefFolioID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string CorporateID { get; set; }
        public string RoomID { get; set; }
        public string RoomNo { get; set; }
        public bool? IsSubFolio { get; set; }
        public string FolioNo { get; set; }
        public string DisplayName { get; set; }
        public decimal? Balance { get; set; }
        public string Status_Term { get; set; }
        public string RoomTypeID { get; set; }
        public decimal? TotalCharges { get; set; }
        public decimal? TotalAccommodation { get; set; }
        public decimal? TotalFoodCharges { get; set; }
        public decimal? TotalMaintenanceCharges { get; set; }
        public decimal? TotalMiscCharges { get; set; }
        public decimal? TotalVoid { get; set; }
        public decimal? TotalDiscount { get; set; }
        public decimal? TotalPayment { get; set; }
        public decimal? TotalTAX { get; set; }
        public bool? IsActive { get; set; }
        public Int64 SeqNo { get; set; }
        public DateTime? UpdateLog { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string ReservationNo { get; set; }
        public string RoomTypeName { get; set; }
        public string Messages { get; set; }
        public int TotalRecords { get; set; }
    }
}
