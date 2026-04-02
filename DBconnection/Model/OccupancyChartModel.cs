using System;
using System.Collections.Generic;

namespace DBconnection.Model
{
    public class OccupancyChartModel
    {
        public string RoomInventoryID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? AsOfDate { get; set; }
        public string RoomID { get; set; }
        public string RoomTypeID { get; set; }
        public string RoomNo { get; set; }
        public string RoomTypeName { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public string RoomStatus_Term { get; set; }
        public decimal? DayRate { get; set; }
        public int? SeqNo { get; set; }
        public List<OccupancyChartStayDatesModel> OccupancyChartStayDatesModel { get; set; }
    }
}
