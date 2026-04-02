using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class WingViewModel : WingModel
    {
        public WingViewModel()
        {
            MapWingName = new List<ProjectTermResultVM>();
            floorList = new List<FloorModel>();
            wingFloorList = new List<WingFloorModel>();
        }
        public List<ProjectTermResultVM> MapWingName { get; set; }
        public List<FloorModel> floorList { get; set; }
        public List<WingFloorModel> wingFloorList { get; set; }
    }
}
