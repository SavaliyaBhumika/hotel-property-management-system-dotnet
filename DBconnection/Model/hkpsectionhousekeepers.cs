using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class hkpsectionhousekeepers
    {

        public string HKPSectionHouseKeeperID { get; set; }
        public string HKPSectionID { get; set; }
        public string HouseKeeperID { get; set; }
        public string SectionManagerID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public bool IsHead { get; set; }
        public DateTime AssignOn { get; set; }
        public string AssignBy { get; set; }
        public string AvgTimePerRoom { get; set; }
        public bool IsActive { get; set; }
        public int SeqNo { get; set; }
        public string selectedHouseKeeperId { get; set; }
        
        public string jsonOldData { get; set; }


    }
}
