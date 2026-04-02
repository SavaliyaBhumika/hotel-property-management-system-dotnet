using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class MiscExpenseBillDetail
    {
        public string MiscExpenseBillDetailID { get; set; }
        public string MiscExpenseBillID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AcctID { get; set; }
        public string ItemID { get; set; }
        public string ItemNarration { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal NetAmt { get; set; }
        public decimal GrossAmt { get; set; }
        public decimal DiscountAmt { get; set; }
        public decimal TAX { get; set; }
        public decimal Total { get; set; }
    }
}
