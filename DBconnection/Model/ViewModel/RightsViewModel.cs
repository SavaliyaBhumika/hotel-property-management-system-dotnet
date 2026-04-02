using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class RightsViewModel
    {
        public RightsViewModel()
        {
            rightmodel = new RightsModel();
            usermenu = new Assignusermenu();
        }
        public RightsModel rightmodel { get; set; }
        public Assignusermenu usermenu { get; set; }
    }
    public class Assignusermenu
    {
        public Assignusermenu()
        {
            RoleList = new List<RoleModel>();
            UserRoleList = new List<UserRoleModel>();
        }

        public List<RoleModel> RoleList { get; set; }
        public List<UserRoleModel> UserRoleList { get; set; }
    }
}
