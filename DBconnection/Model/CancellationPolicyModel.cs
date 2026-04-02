using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class CancellationPolicyModel
    {
        public string CancellationPolicyID{ get; set; }
        public string CompanyID{ get; set; }
        public string PropertyID{ get; set; }
        [Required(ErrorMessage = "This MinDays Required.")]
        public int MinDays{ get; set; }
        [Required(ErrorMessage = "This MaxDays Required.")]
        public int MaxDays{ get; set; }
        [Required(ErrorMessage = "This Deposit Cancellation Charges Required.")]
        public decimal? DepositCancellationCharges{ get; set; }
        [Required(ErrorMessage = "This Rent Cancellation Charges Required.")]
        public decimal? RentCancellationCharges{ get; set; }
        public string PolicyID{ get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime SynchOn { get; set; }
        public bool? IsActive { get; set; }
        public DateTime Updatelog { get; set; }
        public int SeqNo { get; set; }
        public string jsonOldData { get; set; }
    }
}