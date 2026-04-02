using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class RateCardModel
    {
        public string RateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int SeqNo { get; set; }
        [Required(ErrorMessage = "Rate Code is Required.")]
        public string RateCode { get; set; }
        [Required(ErrorMessage = "Rate Name is Required.")]
        public string RateName { get; set; }
        [Required(ErrorMessage = "MapRate Name is Required.")]
        public string MapRateName_Term { get; set; }
        public string RateDetail { get; set; }
       // [Required(ErrorMessage = "This StayType Name Required.")]
        public string StayType_Term { get; set; }
        public string RateType_Term { get; set; }
        //[Required(ErrorMessage = "This PostingAcct Required.")]
        public string PostingAcctID { get; set; }
        [Required(ErrorMessage = "Start Date is Required.")]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "End Date is Required.")]
        public DateTime EndDate { get; set; }
        [Required(ErrorMessage = "Posting Frequency is Required.")]
        public string PostingFrequency_Term { get; set; }
        public int? PkgNoOfNight { get; set; }
        public string Policy { get; set; }
        public bool IsAvailableOnIRS { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdateLog { get; set; }
        public DateTime? CreatedOn { get; set; }        
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public int? TotalReservations { get; set; }
        public bool? IsWithServices { get; set; }
        public int? TotalService { get; set; }
        public int? TotalAmount { get; set; }
        public string jsonOldData { get; set; }
    }
}
