using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class RateCardDetailModel
    {
        public string RateDetailID { get; set; }
        public string RateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public decimal? RackRate { get; set; }
        public decimal? DepositAmt { get; set; }
        public decimal? ExtraServiceAmt { get; set; }
        public decimal? FoodAmt { get; set; }
        public decimal? TotalAmt { get; set; }
        public decimal? RackRateGST { get; set; }
        public decimal? ExtraServiceGST { get; set; }
        public decimal? FoodChargeGST { get; set; }
        public int? OrderNo { get; set; }
        public int SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }

        public bool IsRatedetails { get; set; }
        public string RoomTypeName { get; set; }
        public string DepositName { get; set; }
        public string PostingAcctID { get; set; }
        public string DepositID { get; set; }
    }
}
