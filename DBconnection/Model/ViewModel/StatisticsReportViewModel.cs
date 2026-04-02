using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class StatisticsReportViewModel
    {
        

        
    }
    public class DailyCollectionReport
    {
        public DailyCollectionReport()
        {
            //leaderAcc = new List<dynamic>();
            paymentMode = new List<dynamic>();
            //liability = new List<dynamic>();
            totalAmt = new List<dynamic>();
        }

        //public List<dynamic> leaderAcc { get; set; }
        public List<dynamic> paymentMode { get; set; }
        //public List<dynamic> liability { get; set; }
        public List<dynamic> totalAmt { get; set; }

    }
    public class RateCollectionReport
    {
        public RateCollectionReport()
        {
            roomtype = new List<dynamic>();
            //StatusTerm = new List<dynamic>();
            //Account = new List<dynamic>();
        }

        public List<dynamic> roomtype { get; set; }
        //public List<dynamic> StatusTerm { get; set; }
        //public List<dynamic> Account { get; set; }

    }
    public class OccupancyReportViewModel
    {
        public OccupancyReportViewModel()
        {
            OccupancyDetail = new List<dynamic>();
            totalCount = new List<dynamic>();
        }

        public List<dynamic> OccupancyDetail { get; set; }
        public List<dynamic> totalCount { get; set; }
    }
    public class IncomeReportReportViewModel
        {
            public IncomeReportReportViewModel()
            {
                LedgerReport = new List<dynamic>();
                LiabilityReport = new List<dynamic>();
                Total = new List<dynamic>();
            }

            public List<dynamic> LedgerReport { get; set; }
            public List<dynamic> LiabilityReport { get; set; }
            public List<dynamic> Total { get; set; }
        }
   
}
