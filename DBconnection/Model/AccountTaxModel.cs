using System;

namespace DBconnection.Model
{
    public class AccountTaxModel
    {
        public string AcctTaxID { get; set; }
        public string AcctID { get; set; }
        public string TAXAcctID { get; set; }
        public decimal? TAXRate { get; set; }
        public bool IsTAXFlat { get; set; }
        public string CompanyID { get; set; }
        public DateTime? AssignOn { get; set; }
        public string AssignBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int SeqNo { get; set; }
        public int OrderNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string TAXName { get; set; }
        public string AcctName { get; set; }
        public string AccountCode { get; set; }
        public decimal? accTAXRate { get; set; }
        public string PropertyID { get; set; }
    }
}
