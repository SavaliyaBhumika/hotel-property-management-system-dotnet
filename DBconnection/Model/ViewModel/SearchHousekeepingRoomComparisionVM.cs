using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class SearchHousekeepingRoomComparisionVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime StartDate { get; set; }
        public string RoomTypeID { get; set; }
        public string RoomID { get; set; }
    }

}
