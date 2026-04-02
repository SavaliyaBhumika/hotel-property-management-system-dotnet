using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class WidHousekeepingScheduleViewModel
    {
        public WidHousekeepingScheduleViewModel()
        {
          widhoueshkp = new WidHousekeepingSchedule();
            RoomTypeList = new List<RoomTypesModel>();
        }

        public WidHousekeepingSchedule widhoueshkp { get; set; }
        public List<RoomTypesModel> RoomTypeList { get; set; }
    }
}
