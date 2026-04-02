using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class ViewFolioViewModel
    {
        public string BookID { get; set; }
        public string BookNo { get; set; }
        public string RefBookID { get; set; }
        public string RoomNo { get; set; }
        public string AccountName { get; set; }
        public DateTime EntryDate { get; set; }
        public string Narration { get; set; }
        public decimal Charge { get; set; }
        public decimal Payment { get; set; }
        public decimal TAX { get; set; }
        public string Status_Term { get; set; }
        public string UserName { get; set; }
        public bool IsCharge { get; set; }
        public bool IsPayment { get; set; }
        public string AdjustmentBy { get; set; }
        public string AdjustmentType_Term { get; set; }
        public decimal Rate { get; set; }
        public int Qty { get; set; }
        public string TransactionType_Term { get; set; }
        public string ItemType_Term { get; set; }
        public decimal TotalDeposit { get; set; }
        public string AssociationType_Term { get; set; }
        public decimal DiscountAmt { get; set; }
        public decimal ActualAmt { get; set; }
        public bool IsInvoice { get; set; }

    }
}
