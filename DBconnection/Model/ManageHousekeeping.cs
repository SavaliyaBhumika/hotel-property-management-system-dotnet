using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ManageHousekeeping
    {
       public string HKPReservationID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string HKPSectionID { get; set; }
        public string HouseKeeperID { get; set; }
        public string HKPType_Term { get; set; }
        public string RoomID { get; set; }
        public string CleanType_Term { get; set; }
        public string RoomStatus_Term { get; set; }

        public bool IsScheduledData { get; set; }
        public bool IsOnDemandByMember { get; set; }
        public string MemberID { get; set; }

        public string BedID { get; set; }

        public DateTime HKPDate { get; set; }
        public string RequestStatus_Term { get; set; }

        public string MemberNote { get; set; }

        public string HouseKeeperNote { get; set; }

        public string HKPStatus_Term { get; set; }

        public bool IsActive { get; set; }

        public string WingListid { get; set; }

    }
}
