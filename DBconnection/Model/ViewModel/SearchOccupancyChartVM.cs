using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchOccupancyChartVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? MonthDate { get; set; }
    }
}
