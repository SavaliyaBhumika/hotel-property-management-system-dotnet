using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class HousekeepingRoomMobileVM
    {
        public HousekeepingRoomMobileVM()
        {
            HousekeeperName = new List<dynamic>();
            Scheduledate = new List<dynamic>();

        }
            public List<dynamic> HousekeeperName { get; set; }
        public List<dynamic> Scheduledate { get; set; }
    }
}
