using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class MiscExpenseBillPayment
    {
        public string MiscExpenseBillPaymentID { get; set; }
        public string MiscExpenseBillID { get; set; }
        public string BookID { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal SettleAmt { get; set; }
        public string MOP_Term { get; set; }
        public bool IsCredit { get; set; }
        public string PaymentAcctID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }

        public bool IsPaymentTrue { get; set; }

        public string UserID { get; set; }
        public string VendorID { get; set; }
        public string AssociationID { get; set; }
        public string CounterID { get; set; }
        public decimal Amt { get; set; }
        public string TransactionZone_Term { get; set; }




    }
}
