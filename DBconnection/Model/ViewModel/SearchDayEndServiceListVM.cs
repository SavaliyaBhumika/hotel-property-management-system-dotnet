using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchDayEndServiceListVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? ServiceDate { get; set; }
        public string RoomID { get; set; }
        public string ReservationID { get; set; }
        public string ItemID { get; set; }
    }
}
