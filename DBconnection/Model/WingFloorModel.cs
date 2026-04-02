using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class WingFloorModel
    {
        public string WingID { get; set; }
        public string FloorID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public int? OrderNo { get; set; }
        public int SeqNo { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? AssignOn { get; set; } 
        public string AssignBy { get; set; }
        public int TotalRooms { get; set; }
        public int TotalOccupancy { get; set; }
        public string WingName { get; set; }
        public string FloorNo { get; set; }

    }
}
