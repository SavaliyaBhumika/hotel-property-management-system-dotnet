using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DBconnection.Model.ViewModel
{
   public class hkpsectionsViewModel
    {
        public hkpsectionsViewModel()
        {
            hkpsectionsmodel = new hkpsections();
            sectionhousekeepers = new hkpsectionhousekeepers();
            selectedroomId = new hkpsectionroommapping();
           
            SectionManagerIDs = new string[] { };
            SectionRoomsIDs = new string[] { };
            SectionManagerList = new List<dynamic>();            HKPSectionHouseKeeperList = new List<dynamic>();

            sectionroomlist = new List<dynamic>();            hkpHouseKeeperroomList = new List<dynamic>();

        }

        public hkpsections hkpsectionsmodel { get; set; }
        public hkpsectionhousekeepers sectionhousekeepers { get; set; }
        public hkpsectionroommapping selectedroomId { get; set; }
      
        public string[] SectionManagerIDs { get; set; }
        public string[] SectionRoomsIDs { get; set; }
        public List<dynamic> SectionManagerList { get; set; }        public List<dynamic> HKPSectionHouseKeeperList { get; set; }
        public MultiSelectList HouseKeeperSelectList { get; set; }

        public List<dynamic> sectionroomlist { get; set; }        public List<dynamic> hkpHouseKeeperroomList { get; set; }

    }
}
