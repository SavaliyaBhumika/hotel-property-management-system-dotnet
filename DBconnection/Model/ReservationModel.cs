using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ReservationModel
    {
        public string ReservationID { get; set; }
        [StringLength(12, ErrorMessage = "Maximum 12 characters")]
        public string ReservationNo { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CompanyID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string PropertyID { get; set; }
        public string RefReservationID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MemberID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        [Required(ErrorMessage = "Room Type is Required.")]
        public string RoomTypeID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string RoomID { get; set; }
        public string ParentRoomID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        [Required(ErrorMessage = "Rate Card(s) is Required.")]
        public string RateID { get; set; }

        [Required(ErrorMessage = "Arrival Date is Required.")]
        public DateTime? CheckInDate { get; set; }

        [Required(ErrorMessage = "Departure Date is Required.")]
        public DateTime? CheckOutDate { get; set; }

        public DateTime? ActualCheckInDate { get; set; }
        public DateTime? ActualCheckOutDate { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CorporateID { get; set; }
        public DateTime? ReservationDate { get; set; }

        [StringLength(57, ErrorMessage = "Maximum 57 characters")]
        public string ReservationStatus_Term { get; set; }
        [StringLength(45, ErrorMessage = "Maximum 45 characters")]
        public string SourceOfReservation_Term { get; set; }
        [StringLength(32, ErrorMessage = "Maximum 32 characters")]
        public string RoomNo { get; set; }
        [StringLength(161, ErrorMessage = "Maximum 161 characters")]
        public string MemberName { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string RoomTypeName { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MemberFolioID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CorporateFolioID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string DiscountID { get; set; }
        public int NoOfAdults { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ReservationBy { get; set; }
        public decimal? TotalDeposit { get; set; }
        [StringLength(17, ErrorMessage = "Maximum 17 characters")]
        public string Gender_Term { get; set; }
        [StringLength(265, ErrorMessage = "Maximum 265 characters")]
        public string ReservationNote { get; set; }
        [StringLength(265, ErrorMessage = "Maximum 265 characters")]
        public string MemberNote { get; set; }
        [StringLength(265, ErrorMessage = "Maximum 265 characters")]
        public string HKPNote { get; set; }
        [StringLength(37, ErrorMessage = "Maximum 37 characters")]
        [Required(ErrorMessage = "MOP Type is Required.")]
        public string DefaultMOP_Term { get; set; }

        [Required(ErrorMessage = "Stay Type is Required.")]
        [StringLength(29, ErrorMessage = "Maximum 29 characters")]
        public string StayType_Term { get; set; }
        [StringLength(37, ErrorMessage = "Maximum 37 characters")]
        public string ReservationType_Term { get; set; }

        [Required(ErrorMessage = "Stay# is Required.")]
        public int? NoOfStay { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MarketSegment_Term { get; set; }
        [StringLength(49, ErrorMessage = "Maximum 49 characters")]
        public string SourceOfBusiness_Term { get; set; }
        [StringLength(265, ErrorMessage = "Maximum 265 characters")]
        public string FolioNote { get; set; }
        public bool? IsOverBooked { get; set; } = false;
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdateLog { get; set; }
        public bool? IsActive { get; set; } = false;
        public Int64 SeqNo { get; set; }
        public decimal? FolioBalance { get; set; }
    }
}
