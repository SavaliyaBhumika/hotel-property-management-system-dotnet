using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CollectionModel
    {
        public string TransID { get; set; }
        public string JournalID { get; set; }
        public string RefTransID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AcctID { get; set; }
        public string BookID { get; set; }
        public DateTime? EntryDate { get; set; }
        public decimal? Amt { get; set; }
        public string TransType { get; set; }
        public bool? IsTax { get; set; }
        public decimal?  TaxRate { get; set; }
        public bool? IsTaxFlat { get; set; }
        public string FYID { get; set; }
        public int? HardCodeNo { get; set; }
        public string AccountName { get; set; }
        public string GroupName { get; set; }
        public int? SeqNo { get; set; }
    }
}
