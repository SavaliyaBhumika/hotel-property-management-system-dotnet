using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class OccupancyChartStayDatesModel
    {
        public DateTime? Date { get; set; }

        public string DateName { get; set; }

        public int? Occupancy { get; set; }

        public int? Beds { get; set; }
    }
}
