using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class FolioInvoicePayment
    {
        public string InvoicePaymentID { get; set; }
        public string InvoiceID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string FolioID { get; set; }
        public string PaymentBookID { get; set; }
        public string ReceiptNo { get; set; } = null;
        public DateTime EntryDate { get; set; }
        public decimal SettleAmt { get; set; }
        public int SeqNo { get; set; }
        public int NoOfDays { get; set; } = 0;
    }

    public class InvoiceDetailPayment
    {
        public string InvoiceDetailPayID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string InvoiceID { get; set; }
        public string InvoiceDetailID { get; set; }
        public string InvoicePaymentID { get; set; }
        public string ChargeBookID { get; set; }
        public string ChargeAcctID { get; set; }
        public string DiscountBookID { get; set; }
        public string PaymentBookID { get; set; }
        public string PaymentAcctID { get; set; }
        public string MOP_Term { get; set; }
        public decimal ChargeAmt { get; set; }
        public decimal PaymentAmt { get; set; }
        public decimal DiscountAmt { get; set; }
        public decimal DueAmt { get; set; }
        public string Status_Term { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal IGST { get; set; }
        public decimal Tax { get; set; }
        public int SeqNo { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdateLog { get; set; }
    }
}
