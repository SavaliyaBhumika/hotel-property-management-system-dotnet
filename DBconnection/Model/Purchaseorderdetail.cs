using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class Purchaseorderdetail
    {
        public string PODetailID { get; set; }
        public string PurchaseOrderID { get; set; }
        public string CompanyID { get; set; }
        public string ItemID { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal TAX { get; set; }
        public decimal Total { get; set; }
        public decimal Discount { get; set; }
        public string BillDetailID { get; set; }
        public string ItemDetail { get; set; }
        public string ItemName { get; set; }
        
    }
}
