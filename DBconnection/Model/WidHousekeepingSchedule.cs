using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class WidHousekeepingSchedule
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string HKPSectionID { get; set; }
        public string HouseKeeperID { get; set; }
        public string HKPSectionname { get; set; }
        public string RoomID { get; set; }
        public string RoomTypeID { get; set; }
        public string ReservationNo { get; set; }
        public string RoomNo { get; set; }

        public bool IsScheduledData { get; set; }
        public bool IsOnDemandByMember { get; set; }
        public string Roomtypename { get; set; }

        public string BedID { get; set; }

        public DateTime HKPDate { get; set; }
        public string hkpType_Term { get; set; }

        public string CleanType_Term { get; set; }

        public string RoomStatus_Term { get; set; }

        public string Reservationstatus { get; set; }
        public string Reservationdetails { get; set; }

        public bool IsActive { get; set; }

    }
}
