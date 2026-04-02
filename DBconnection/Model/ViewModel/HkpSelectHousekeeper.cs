using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class HkpSelectHousekeeper
    {
        public HkpSelectHousekeeper()
        {
            AssignHouseKeeper = new ManageHousekeeping();
            AssignedSelectHousekeeper = new List<dynamic>();
        }
        public List<dynamic> AssignedSelectHousekeeper { get; set; }
        public ManageHousekeeping AssignHouseKeeper { get; set; }
    }
}
