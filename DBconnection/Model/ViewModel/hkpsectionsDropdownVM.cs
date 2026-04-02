using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
  public  class hkpsectionsDropdownVM
    {
        public string HKPSectionID { get; set; }
        public string SectionManagerID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string UserType_Term { get; set; }

    }


    public class hkpsectionsResultVM
    {
        public String userID { get; set; }
        public String DisplayName { get; set; }
        public string SectionManagerID { get; set; }
        public bool IsDafault { get; set; }
        public int OrderNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
    }



    public class hkpsectionsdynamicViewModel    {        public hkpsectionsdynamicViewModel()        {            SectionManagerList = new List<dynamic>();            HKPSectionHouseKeeperList = new List<dynamic>();        }        public List<dynamic> SectionManagerList { get; set; }        public List<dynamic> HKPSectionHouseKeeperList { get; set; }    }


    public class HKPHouseKeeperResultVM : hkpsections
    {
        public String userID { get; set; }
        public String DisplayName { get; set; }
        public String HouseKeeperID { get; set; }
        public bool IsDafault { get; set; }
        public int OrderNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
    }



   // hkpsectionroommapping
        public class hkpsectionroommappingDropdownVM
    {
        public string HKPSectionID { get; set; }
        public string HKPSectionRoomID { get; set; }
        public string SectionManagerID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }

    }

    public class hkpsectionroommappingViewModel    {        public hkpsectionroommappingViewModel()        {            sectionroomlist = new List<dynamic>();        }        public List<dynamic> sectionroomlist { get; set; }    }

    /// end  hkpsectionroommapping
}
