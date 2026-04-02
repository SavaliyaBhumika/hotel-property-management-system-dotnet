using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class TrialBalanceReportViewModel
    {
        public string Group { get; set; }
        public string SubGroup { get; set; }
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal CurrentBalance { get; set; }

    }
}
