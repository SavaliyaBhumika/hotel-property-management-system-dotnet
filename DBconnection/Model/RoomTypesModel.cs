using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace DBconnection.Model
{
    public class RoomTypesModel
    {
        public string RoomTypeID { get; set; }
        public string CompanyID {get;set;}
        public string PropertyID {get; set;}
        [Required(ErrorMessage = "Room Type Name is Required.")]
        public string RoomTypeName {get; set;}
        public string SeqNo  {get;}
        [Required(ErrorMessage = "Mapping Room Type Name is Required.")]
        public string MapRoomTypeName_Term  {get; set;}
        public string RoomTypeDetail  {get; set;}
        public string RoomTypeDescription { get; set; }
        public string Thumbnail  {get; set;}
        //public IFormFile ThumbnailImage { get; set; }
        public string Status_Term  {get; set;}
        [Required(ErrorMessage = "Rack Rate is Required.")]
        public decimal RackRate  {get; set;}
        [Required(ErrorMessage = "Credit Limit is Required.")]
        public decimal CreditLimit  {get; set;}
        [Required(ErrorMessage = "Numers Of Beds is Required.")]
        public int NoOfBeds  {get; set;}
        //[Required(AllowEmptyStrings = false)]
        public int SBArea  {get; set;}
        //[Required(AllowEmptyStrings = false)]
        public int CarpetArea  {get; set;}
        public int TotalRooms  {get; set;}
        public int TotalBeds  {get; set;}
        public bool IsAvailableOnIRS  {get; set;}
        public bool IsOverBookingAllowed  {get; set;}
        public bool? IsActive  {get; set;}
        public DateTime? UpdateLog  {get; set;}
        public DateTime? CreatedOn  {get; set;}
        public string CreatedBy  {get; set;}
        public DateTime? UpdatedOn  {get; set;}
        public string UpdatedBy  {get; set;}
        public int OrderNo  {get; set;}
        public bool? IsSynch  {get; set;}
        public DateTime?  SynchOn  {get; set;}
        public decimal TotalDeposit  {get; set;}
        public decimal DepositAmt { get; set; }
        public int NoOfAdults  {get; set;}
        [Required(ErrorMessage = "Bed Type is Required.")]
        public string BedType_Term  {get; set;}

        //Ratecard related fields
        public bool IsRatedetails { get; set; }
        public decimal RackRateGST { get; set; }
        public decimal FoodRate { get; set; }
        public decimal FoodRateGST { get; set; }
        public decimal ExtraService { get; set; }
        public decimal ExtraServiceGST { get; set; }
        public decimal TotalRate { get; set; }
        //Ratecard related fields
        public RoomTypeImageModel roomTypeImageModel { get; set; }
         public string jsonOldData { get; set; }
        public string ThumbnailImagePath { get; set; }
    }
    public class RoomTypeImageModel
    {
        public IFormFile ThumbnailImage { get; set; }
     
    }
}