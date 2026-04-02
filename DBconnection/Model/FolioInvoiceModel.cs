using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class FolioInvoiceModel
    {
        public string InvoiceID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string InvoiceNo { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
         public string MemberID { get; set; }
        public string BillTo_Term { get; set; }
        public string AssociationID { get; set; }
        public string Status_Term { get; set; }
        public decimal BillAmt { get; set; }
        public decimal ReceivedAmt { get; set; }
        public decimal DueAmt { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TAX { get; set; }
        public string BillingAddressID { get; set; }
        public string BillingNote { get; set; }
        public bool IsActive { get; set; }
        public TimeSpan UpdateLog { get; set; }
        public int SeqNo { get; set; }
        public string BillingLocation_Term { get; set; }
        public string UserID { get; set; }
        public string FolioID { get; set; }
        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }
        public string ReservationID { get; set; }
        public int TotalNights { get; set; }
        public string InvoiceDetail { get; set; }
        public bool IsEmail { get; set; } = false;
        public decimal BalanceAmt { get; set; }

    }
}
