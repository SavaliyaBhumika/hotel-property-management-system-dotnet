using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class ReservationViewModel
    {
        public ReservationViewModel()
        {
            Reservation = new ReservationModel();
            Member = new ReservationViewModel_Member();
            MemBankDetail = new ReservationViewModel_MemBankDetail();
            ResBlockDateRate = new List<Reservation_ResBlockDateRateModel>();
            ResService = new List<Reservation_ResServiceModel>();
            MemberDocument = new List<ReservationViewModel_MemDocument>();
        }
        public ReservationModel Reservation { get; set; }
        public ReservationViewModel_Member Member { get; set; }
        public ReservationViewModel_MemBankDetail MemBankDetail { get; set; }
        public List<Reservation_ResBlockDateRateModel> ResBlockDateRate { get; set; }
        public List<Reservation_ResServiceModel> ResService { get; set; }
        public List<ReservationViewModel_MemDocument> MemberDocument { get; set; }
    }


    public class ReservationViewModel_Member
    {
        [StringLength(10, ErrorMessage = "Maximum 10 characters")]
        [Required(ErrorMessage = "Title is Required.")]
        public string Title { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "First Name is Required.")]
        public string FirstName { get; set; }
        [StringLength(45, ErrorMessage = "Maximum 45 characters")]
        [Required(ErrorMessage = "Last Name is Required.")]
        public string LastName { get; set; }


        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MemberID { get; set; }
        [Required(ErrorMessage = "Contact No. is Required.")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(13, MinimumLength = 10, ErrorMessage = "Maximum 13 characters")]
        [RegularExpression(@"^.{10,}$", ErrorMessage = "Minimum 10 characters required")]
        public string MobileNo { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        [Required(ErrorMessage = "EmailID is Required.")]
        public string EMail { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string PermanentAddressID { get; set; }

        [StringLength(320, ErrorMessage = "Maximum 320 characters")]
        public string Add1 { get; set; }
        [StringLength(320, ErrorMessage = "Maximum 320 characters")]
        public string Add2 { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "City is Required.")]
        public string City { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        public string ZipCode { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "State is Required.")]
        public string State { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "Country is Required.")]
        public string Country { get; set; }
        [StringLength(67, ErrorMessage = "Maximum 67 characters")]
        [Required(ErrorMessage = "Company Name is Required.")]
        public string CompanyName { get; set; }

    }

    public class ReservationViewModel_MemBankDetail
    {
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MemBankDetailID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MemberID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CompanyID { get; set; }

        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        public string ACHolderName { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        public string ACBankName { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        public string ACBranchName { get; set; }
        [StringLength(17, ErrorMessage = "Maximum 17 characters")]
        public string ACNo { get; set; }
        [StringLength(11, ErrorMessage = "Maximum 11 characters")]
        public string ACIFSCCode { get; set; }
        public DateTime? UpdateLog { get; set; }
    }

    public class ReservationViewModel_MemDocument
    {
        public string DocumentID { get; set; }
        public string AssociattionID { get; set; }
        public string AssociationType_Term { get; set; }
        public string DocumentType_Term { get; set; }
        public string DocumentTitle { get; set; }
        public string FileName { get; set; }
        public string DocumentPath { get; set; }
        public string DocumentNo { get; set; }
        public string Thumbnail { get; set; }
        public string Status_Term { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }

    public class ChangeReservationStatusViewModel_Member
    {
        [Required(ErrorMessage = "ReservationID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ReservationID { get; set; }
    }


    public class ReservationCheckInReservationModel
    {
        [Required(ErrorMessage = "ReservationID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ReservationID { get; set; }

        public string CompanyID { get; set; }

        public string PropertyID { get; set; }

        [Required(ErrorMessage = "UpdateLog is Required.")]
        public DateTime? UpdateLog { get; set; }

        public string UserID { get; set; }

        [Required(ErrorMessage = "CounterID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CounterID { get; set; }

        [Required(ErrorMessage = "RoomID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string RoomID { get; set; }

        public string RoomNo { get; set; }

    }


    public class ReservationCheckOutReservationModel
    {
        [Required(ErrorMessage = "ReservationID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ReservationID { get; set; }

        public string CompanyID { get; set; }

        public string PropertyID { get; set; }

        [Required(ErrorMessage = "UpdateLog is Required.")]
        public DateTime? UpdateLog { get; set; }

        public string UserID { get; set; }

        [Required(ErrorMessage = "CounterID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CounterID { get; set; }

        [Required(ErrorMessage = "FolioID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string FolioID { get; set; }

        [Required(ErrorMessage = "MemberID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MemberID { get; set; }


    }

    public class ReservationCancelReservationModel
    {
        [Required(ErrorMessage = "ReservationID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ReservationID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }

        [Required(ErrorMessage = "UpdateLog is Required.")]
        public DateTime? UpdateLog { get; set; }

        public string UserID { get; set; }

        [Required(ErrorMessage = "CounterID is Required.")]
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CounterID { get; set; }

        public string CancelNote { get; set; }
    }

    public class ReservationMoveRoomModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string OldRoomID { get; set; }
        public string NewRoomID { get; set; }
        public string NewRoomNo { get; set; }
        public string OldRoomTypeID { get; set; }
        public string NewRoomTypeID { get; set; }
        public string NewRoomTypeName { get; set; }
        public string NewRateID { get; set; }
        public string MoveRoomID { get; set; }
        public string RequestNote { get; set; }
        public DateTime UpdateLog { get; set; }
        public List<Reservation_ResBlockDateRateModel> ResBlockDateRate { get; set; }
        public List<Reservation_ResServiceModel> ResService { get; set; }

        public string PaymentMOP { get; set; }
        public string PaymentAcct { get; set; }
        public decimal? PaymentAmount { get; set; }
        public string PaymentNotes { get; set; }
        public string CounterID { get; set; }


    }

    public class ExtendReservationRoomModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public DateTime NewCheckOutDate { get; set; }
        public DateTime UpdateLog { get; set; }
        public List<Reservation_ResBlockDateRateModel> ResBlockDateRate { get; set; }
        public List<Reservation_ResServiceModel> ResService { get; set; }
    }

    public class GetCheckOutReservationDataModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string FolioID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
    }


    public class CheckOutReservationViewModel
    {
        public CheckOutReservationViewModel()
        {
            Reservation = new ReservationModel();
            UnPostedAccommodationCharges = new List<dynamic>();
            UnPostedServiceCharges = new List<dynamic>();
            DepositList = new List<dynamic>();
        }
        public ReservationModel Reservation { get; set; }
        public List<dynamic> UnPostedAccommodationCharges { get; set; }
        public List<dynamic> UnPostedServiceCharges { get; set; }
        public List<dynamic> DepositList { get; set; }
    }

    public class CancelReservationViewModel
    {
        public CancelReservationViewModel()
        {
            Reservation = new ReservationModel();
            CancelReservationChargesAndDepositList = new CancelReservationChargesAndDepositListModel();
        }
        public ReservationModel Reservation { get; set; }
        public CancelReservationChargesAndDepositListModel CancelReservationChargesAndDepositList { get; set; }
    }

    public class CancelReservationChargesAndDepositListModel
    {
        public CancelReservationChargesAndDepositListModel()
        {
            DepositList = new List<dynamic>();
        }
        public List<dynamic> DepositList { get; set; }
        public decimal DepositCancellationCharge { get; set; } = 0;
        public decimal RentCancellationCharge { get; set; } = 0;
        public decimal DepositCharge { get; set; } = 0;
        public decimal DepositTransferToFolio { get; set; } = 0;
        public decimal DepositRefund { get; set; } = 0;
        public string CancellationPostAcctID { get; set; } = "";
    }

    public class CancelReservationDepositChargeAndDepositTransferModel
    {
        public CancelReservationDepositChargeAndDepositTransferModel()
        {
            QuickPostInAccount = new List<ReservationTransaction_QuickPostInAccount>();
            DepositTransferred = new List<ReservationTransaction_DepositTransferred>();

        }
        public List<ReservationTransaction_QuickPostInAccount> QuickPostInAccount { get; set; }
        public List<ReservationTransaction_DepositTransferred> DepositTransferred { get; set; }

    }

    public class NoShowReservation
    {
        public string ReservationID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime UpdateLog { get; set; }
        public string UserID { get; set; }

    }

    public class NonArrivalReservation
    {
        public string ReservationID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime UpdateLog { get; set; }
        public string UserID { get; set; }

    }

    public class ReservationCheckInPayment
    {
        public decimal? Amt { get; set; }
    }
}
