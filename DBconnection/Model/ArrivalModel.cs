using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ArrivalModel
    {

        public string ReservationID { get; set; }
        public string ReservationNo { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RefReservationID { get; set; }
        public string MemberID { get; set; }
        public string RoomTypeID { get; set; }
        public string RoomID { get; set; }
        public string ParentRoomID { get; set; }
        public string RateID { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public DateTime? ActualCheckInDate { get; set; }
        public DateTime? ActualCheckOutDate { get; set; }
        public string CorporateID { get; set; }
        public DateTime? ReservationDate { get; set; }
        public string ReservationStatus_Term { get; set; }
        public string SourceOfReservation_Term { get; set; }
        public string RoomNo { get; set; }
        public string MemberName { get; set; }
        public string RoomTypeName { get; set; }
        public string MemberFolioID { get; set; }
        public string CorporateFolioID { get; set; }
        public string DiscountID { get; set; }
        public int? NoOfAdults { get; set; }
        public string ReservationBy { get; set; }
        public decimal? TotalDeposit { get; set; }
        public string Gender_Term { get; set; }
        public string ReservationNote { get; set; }
        public string MemberNote { get; set; }
        public string HKPNote { get; set; }
        public string DefaultMOP_Term { get; set; }
        public string StayType_Term { get; set; }
        public string ReservationType_Term { get; set; }
        public int? NoOfStay { get; set; }
        public string MarketSegment_Term { get; set; }
        public string SourceOfBusiness_Term { get; set; }
        public string FolioNote { get; set; }
        public bool? IsOverBooked { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdateLog { get; set; }
        public bool? IsActive { get; set; }
        public int? SeqNo { get; set; }
        public decimal? FolioBalance { get; set; }
    }
}
