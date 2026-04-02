using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
   public class Purchaseorder
    {
        public string PurchaseOrderID { get; set; }
        public string CompanyID { get; set; }
        [Required(ErrorMessage = "PurchaseOrder Date is Required.")]
        public DateTime PurchaseOrderDate { get; set; }
        [Required(ErrorMessage = "PurchaseOrderNo is Required.")]
        public string PurchaseOrderNo { get; set; }
        public string VendorID { get; set; }
        [Required(ErrorMessage = "VendorName is Required.")]
        public string VendorName { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string Status_Term { get; set; }
        public string BillID { get; set; }

        public string QuotationNo { get; set; }
        public string PaymentTerms { get; set; }
    }
}
