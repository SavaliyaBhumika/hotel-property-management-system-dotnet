using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchFolioTransactionOverrideVM
    {
        public string BookID { get; set; }
        public decimal OverrideAmt { get; set; }
        public string OverrideReason { get; set; }
        public string OverrideByUserID { get; set; }
        public string OverrideByCounterID { get; set; }

    }
}
