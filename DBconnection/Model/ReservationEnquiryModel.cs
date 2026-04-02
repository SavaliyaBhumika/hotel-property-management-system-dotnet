using System;
using System.ComponentModel.DataAnnotations;

namespace DBconnection.Model
{
    public class ReservationEnquiryModel
    {
       
        public string EnquiryID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }

        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        [Required(ErrorMessage = "Room Type is Required.")]
        public string RoomTypeID { get; set; }

        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        [Required(ErrorMessage = "Rate Card(s) is Required.")]
        public string RateID { get; set; }

        [StringLength(10, ErrorMessage = "Maximum 10 characters")]
        [Required(ErrorMessage = "Title is Required.")]
        public string Title { get; set; }

        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "First Name is Required.")]
        public string FirstName { get; set; }

        [StringLength(45, ErrorMessage = "Maximum 45 characters")]
        [Required(ErrorMessage = "Last Name is Required.")]
        public string LastName { get; set; }

        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        [Required(ErrorMessage = "EmailID is Required.")]
        public string EMail { get; set; }

        [Required(ErrorMessage = "Contact No. is Required.")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(13, MinimumLength = 10, ErrorMessage = "Maximum 13 characters")]
        [RegularExpression(@"^.{10,}$", ErrorMessage = "Minimum 10 characters required")]
        public string MobileNo { get; set; }

        [StringLength(320, ErrorMessage = "Maximum 320 characters")]
        public string Add1 { get; set; }

        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string City { get; set; }

        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string State { get; set; }

        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string Country { get; set; }

        public DateTime? DateOfEnquiry { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public decimal? TotalAccommodation { get; set; } = 0;
        public decimal? TotalFood { get; set; } = 0;
        public decimal? TotalMaintenace { get; set; } = 0;
        public decimal? AccommoDationGST { get; set; } = 0;
        public decimal? FoodGST { get; set; } = 0;
        public decimal? MaintenanceGST { get; set; } = 0;
        public decimal? TotalCharge { get; set; } = 0;

        [Required(ErrorMessage = "Stay Type is Required.")]
        [StringLength(29, ErrorMessage = "Maximum 29 characters")]
        public string StayType_Term { get; set; }
        public string SalesType_Term { get; set; }

        [Required(ErrorMessage = "Arrival Date is Required.")]
        public DateTime? CheckInDate { get; set; }

        [Required(ErrorMessage = "Departure Date is Required.")]
        public DateTime? CheckOutDate { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public string SourceOfBusinesss_Term { get; set; }
        public string RefMemberID { get; set; }
        public string RefEmployeeID { get; set; }
        public bool? IsActive { get; set; }
        public int? SeqNo { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string ReservationID { get; set; }

        [Required(ErrorMessage = "Stay# is Required.")]
        public int? NoOfStay { get; set; }
        public string PreferredRoomID { get; set; }

        [StringLength(12, ErrorMessage = "Maximum 12 characters")]
        public string InquiryNo { get; set; }

        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string RoomTypeName { get; set; }

        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "Company Name is Required.")]
        public string CompanyName { get; set; }
    }
}
