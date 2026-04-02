using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ResServiceListModel
    {
        public string ResServiceID { get; set; }
        public string ReservationID { get; set; }
        public string ResBlockDateRateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RateServiceID { get; set; }
        public string ItemID { get; set; }
        public string ServicePackageID { get; set; }
        public int? Qty { get; set; }
        public decimal? Amt { get; set; }
        public decimal? TAX { get; set; }
        public decimal? Total { get; set; }
        public DateTime? ServiceDate { get; set; }
        public DateTime? PostingDate { get; set; }
        public string BookID { get; set; }
        public string ReRouteFolioID { get; set; }
        public TimeSpan? UpdateLog { get; set; }
        public Int64 SeqNo { get; set; }
        public DateTime? AddedOn { get; set; }
        public string AddedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public string RateID { get; set; }
        public string PostingAcctID { get; set; }
    }

    public class Reservation_ResServiceModel
    {
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ResServiceID { get; set; } = "";
        public DateTime? date { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CompanyID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string PropertyID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string RateServiceID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ItemID { get; set; }
        public decimal? Amt { get; set; } = 0;
        public decimal? TAX { get; set; } = 0;
        public decimal? Total { get; set; } = 0;
        public int? Qty { get; set; } = 0;
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string PostingAcctID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string ItemName { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string RateID { get; set; }
        public string ItemType_Term { get; set; }
        public string DiscountID { get; set; }
        public decimal? DiscountAmt { get; set; } = 0;

    }

    public class Reservation_ResServiceBulkSaveModel
    {
        public Reservation_ResServiceBulkSaveModel()
        {
            ResService = new List<Reservation_ResServiceModel>();
        }
        public List<Reservation_ResServiceModel> ResService { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string UserID { get; set; }
        public string ReservationID { get; set; }

    }
}
