using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SaveCloseCounterModel
    {
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string CounterLogID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public decimal BeginningAmt { get; set; }
        public decimal SuggestedAmt { get; set; }
        public decimal DroppedAmt { get; set; }
        public decimal NewOpeningDrawerAmt { get; set; }
        public bool IsShort { get; set; }
        public string Reason { get; set; }
        public bool IsCloseAtDayEnd { get; set; }
        public bool IsOver { get; set; }
        public string CounterCloseSummery { get; set; }
    }
}
