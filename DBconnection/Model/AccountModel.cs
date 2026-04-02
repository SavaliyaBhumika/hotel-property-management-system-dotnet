using System;
using System.ComponentModel.DataAnnotations;

namespace DBconnection.Model
{
    public class AccountModel
    {
        public string AcctID { get; set; }
        public string CompanyID { get; set; }
        [Required(ErrorMessage = "Account Group is Required.")]
        public string AcctGroupID { get; set; }
        [Required(ErrorMessage = "Parent Account Group is Required.")]
        public string ParentAcctGroupID { get; set; }
        public string BalanceType_Term { get; set; }
        public bool? IsDefaultAccount { get; set; }
        public int? HardCodeNo { get; set; }
        //[Required(ErrorMessage = "Account Purpose Term is Required.")]
        public string AccountPurpose_Term { get; set; }
        [Required(ErrorMessage = "Opening Balance is Required.")]
        public decimal? OpeningBalance { get; set; }
        [Required(ErrorMessage = "Current Balance is Required.")]
        public decimal? CurrentBalance { get; set; }
        public bool? IsTAXFlat { get; set; }
        //[Required(ErrorMessage = "TAX Rate is Required.")]
        public decimal? TAXRate { get; set; }
        public bool? IsTAXRefundable { get; set; }
        public string MOP_Term { get; set; }
        public string DisplayName { get; set; }
        [Required(ErrorMessage = "Account Name is Required.")]
        public string AccountName { get; set; }
        [Required(ErrorMessage = "Account Code is Required.")]
        public string AccountCode { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public int? SeqNo { get; set; }
        public int? OrderNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int TotalRecords { get; set; }
        public string GroupName { get; set; }
        public string SubGroupName { get; set; }
        public string BalanceWithType { get; set; }
        public bool IsCheckedTaxes { get; set; }
        public bool IsCheckedTaxes1 { get; set; }
        public bool mop { get; set; }
        public bool mop1 { get; set; }
        public string PropertyID { get; set; }

    }
}
