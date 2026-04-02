using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class hkpsectionroommapping
    {
        public string HKPSectionRoomID { get; set; }
        public string HKPSectionID { get; set; }
        public string RoomID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string WingID { get; set; }
        public string FloorID { get; set; }

        public string RoomTypeID { get; set; }
        public string RoomNo { get; set; }
        public DateTime IdealTimeToComplete { get; set; }
        public DateTime AvgTimeToComplete { get; set; }
        public DateTime AssignOn { get; set; }
        public string AssignBy { get; set; }
        public string PreferredHouseKeeperID { get; set; }
        
        public bool IsActive { get; set; }
        public int SeqNo { get; set; }
        public string selectedHouseKeeperroomid { get; set; }

        public string jsonOldData { get; set; }
    }
}
