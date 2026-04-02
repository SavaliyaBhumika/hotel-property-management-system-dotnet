using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ResBlockDateRateModel
    {
        public string ResBlockDateRateID { get; set; }
        public string RateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? BlockDate { get; set; }
        public decimal? RoomRate { get; set; }
        public decimal? TAX { get; set; }
        public string PostingAcctID { get; set; }
        public decimal? FoodCharges { get; set; }
        public decimal? FoodTAX { get; set; }
        public decimal? MaintenanceCharges { get; set; }
        public decimal? MaintenanceTAX { get; set; }
        public string RoomID { get; set; }
        public string RoomNo { get; set; }
        public string RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public string ReRouteFolioID { get; set; }
        public decimal? RateCardRate { get; set; }
        public string DiscountID { get; set; }
        public decimal? DiscountAmt { get; set; }
        public decimal? ReRouteCharge { get; set; }
        public string BookID { get; set; }
        public string BookNo { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public Int64 SeqNo { get; set; }
        public string RateCardDetailID { get; set; }
        public DateTime? PostingDate { get; set; }
        public string ReservationID { get; set; }

    }

    public class Reservation_ResBlockDateRateModel
    {
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ResBlockDateRateID { get; set; } = "";
        public DateTime? date { get; set; }
        public decimal? RackRate { get; set; } = 0;
        public decimal? ExtraServiceAmt { get; set; } = 0;
        public decimal? FoodAmt { get; set; } = 0;
        public decimal? RackRateGST { get; set; } = 0;
        public decimal? ExtraServiceGST { get; set; } = 0;
        public decimal? FoodChargeGST { get; set; } = 0;
        public decimal? TotalAmt { get; set; } = 0;
        public decimal? Extra { get; set; } = 0;
        public decimal? DiscountAmt { get; set; } = 0;
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string PostingAcctID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string RateCardDetailID { get; set; }

        public decimal? ServiceDiscountAmt { get; set; } = 0;
        public decimal? FoodDiscountAmt { get; set; } = 0;

        private bool _isDiscount = false;
        public bool isDiscount
        {
            get => FoodDiscountAmt > 0 || ServiceDiscountAmt > 0 || DiscountAmt > 0 ? true : false;
            set
            {
                _isDiscount = value;
            }
        }
        //public bool isDiscount { get; set; } = false;
    }


}
