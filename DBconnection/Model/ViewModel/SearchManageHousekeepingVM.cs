using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class SearchManageHousekeepingVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string RoomID { get; set; }
        public string HKPType_Term { get; set; }
        public string CleanType_Term { get; set; }
        public string RoomStatus_Term { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string  HKPSectionID { get; set; }
        public string HouseKeeperID { get; set; }
        public string HKPStatus_Term { get; set; }

        public string WingID { get; set; }
        public string FloorID { get; set; }
        public string RoomTypeID { get; set; }

        public DateTime? Updatelog { get; set; }

    }
}
