using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class DepositModel
    {
        public string DepositID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [Required(ErrorMessage = "Deposit Name is Required.")]
        public string DepositName { get; set; }
        [Required(ErrorMessage = "Mapping is Required.")]
        public string MapDepositName_Term { get; set; }
        public string DepositDetail { get; set; }
        [Required(ErrorMessage = "Deposit Amount is Required.")]
        public decimal DepositAmount { get; set; }
        public bool IsDepositFlat { get; set; }
        [Required(ErrorMessage = "Deposit Type is  Required.")]
        public string DepositType_Term { get; set; }
        [Required(ErrorMessage = "Account is Required.")]
        public string PostingAcctID { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public int SeqNo { get; set; }
        public bool IsDepositChecked { get; set; }
        public string jsonOldData { get; set; }
    }
}
