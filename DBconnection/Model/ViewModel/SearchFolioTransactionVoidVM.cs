using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchFolioTransactionVoidVM
    {
        public string BookId { get; set; }
        public string VoidReason { get; set; }
        public string VoidByUserID { get; set; }
        public string VoidByCounterID { get; set; }
        public string BookNo { get; set; }
        public DateTime EntryDate { get; set; }
        public string Narration { get; set; }
        public decimal Charge { get; set; }
        public decimal Payment { get; set; }
        public decimal TotalDeposit { get; set; }
    }
}
