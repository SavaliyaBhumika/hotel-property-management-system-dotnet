using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class DiscountsModel
    {
        public string DiscountID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [Required(ErrorMessage = "Discount Code is Required.")]
        public string DiscountCode { get; set; }
        [Required(ErrorMessage = "Discount Name is Required.")]
        public string DiscountName { get; set; }
        [Required(ErrorMessage = "Select Discount Name is Required.")]
        public string MapDiscountName_Term { get; set; }
        public string DiscountDetail { get; set; }
        [Required(ErrorMessage = "Discount Type is Required.")]
        public string DiscountType_Term { get; set; }
        public bool? IsAccommodationOnly { get; set; }
        [Required(ErrorMessage = "Discount Amount is Required.")]
        public decimal? DiscountAmount { get; set; }
        public bool IsDiscountFlat { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public int SeqNo { get; set; }
        public int? OrderNo { get; set; }
        [Required(ErrorMessage = "Discount Transaction Type is Required.")]
        public string DiscountTransType_Term { get; set; }
        public string jsonOldData { get; set; }

        public int MinStay { get; set; }
        public string ApplicableMonths { get; set; }

        public bool IsMoveRoom { get; set; }
        public bool IsDepositForfeited { get; set; }
        public bool IsEarlycheCkout { get; set; }
    }
}