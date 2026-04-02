using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class ManageHousekeepingViewModel
    {
        public ManageHousekeepingViewModel()
        {
            hkpmanage = new ManageHousekeeping();
            WingList = new List<WingModel>();
           WingFloorList = new List<WingFloorModel>();
           RoomTypeList = new List<RoomTypesModel>();
            Assignedhousekeeping =new List<dynamic>();
        }

        ManageHousekeeping  hkpmanage { get; set; }
        public List<WingModel> WingList { get; set; }
        public List<WingFloorModel> WingFloorList { get; set; }
        public List<RoomTypesModel> RoomTypeList { get; set; }
        public List<dynamic> Assignedhousekeeping { get; set; }
    }
}
