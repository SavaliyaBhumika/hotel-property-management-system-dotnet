using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class RoomsModel
    {
        public string RoomID { get; set; }
        [Required(ErrorMessage = "Room Type is Required.")]
        public string RoomTypeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int SeqNo { get; }
        [Required(ErrorMessage = "Room Number is Required.")]
        public string RoomNo { get; set; }
        public string RefRoomID { get; set; }
        [Required(ErrorMessage = "Wing is Required.")]
        public string WingID { get; set; }
        [Required(ErrorMessage = "Floor is Required.")]
        public string FloorID { get; set; }
        public string BedType_Term { get; set; }
        public int SBArea { get; set; }
        public int CarpetArea { get; set; }
        public string LocationDetail { get; set; }
        public string Thumbnail { get; set; }
        public string CurrentStatus_Term { get; set; }
        public string Status_Term { get; set; }
        public int OrderNo { get; set; }
        [Required(ErrorMessage = "Key Number is Required.")]
        public string KeyNo { get; set; }
        [Required(ErrorMessage = "Extension Number is Required.")]
        public string ExtensionNo { get; set; }
        public int? MaxAdults { get; set; }
        public int? MaxChilds { get; set; }
        public string HKPSectionID { get; set; }
        public string MinimalHKPDays_Term { get; set; }
        public string FullHKPDays_Term { get; set; }
        public string DataLog1 { get; set; }
        public string DataLog2 { get; set; }
        public string InvestorID { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string PropertyRegistrationID { get; set; }
        public string RegistrationNo { get; set; }
        public bool IsAvailableOnIRS { get; set; }
        public bool? IsActive { get; set; }
        public DateTime UpdateLog { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public int NoOfBeds { get; set; }
        public string BedNo { get; set; }
        public string RoomTypeName { get; set; }
        public string WingName { get; set; }
        public string FloorNo { get; set; }
        public bool IsAddNewBed { get; set; }
         public string jsonOldData { get; set; }
        public string DisplayRoomNo { get; set; }

    }
}
