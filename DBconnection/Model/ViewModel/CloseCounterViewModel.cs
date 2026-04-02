using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DBconnection.Model
{
    public class CloseCounterViewModel
    {
        public CloseCounterViewModel()
        {
            //AccountLedgerModel = new List<AccountLedgerReportModel>();
            counterAccountList = new List<dynamic>();
            counterDetail = new List<dynamic>();
        }

        //public List<AccountLedgerReportModel> AccountLedgerModel { get; set; }
        public List<dynamic> counterAccountList { get; set; }
        public List<dynamic> counterDetail { get; set; }
    }
}
