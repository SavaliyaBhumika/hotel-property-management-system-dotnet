using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class RoleViewModel
    {
        public RoleViewModel()
        {
            roleModel = new RoleModel();
            userTypeTermList = new List<ProjectTermResultVM>();
            roleTypeTermList = new List<ProjectTermResultVM>();
            groupRights = new List<GroupRightModel>(); 
        }
        public RoleModel roleModel { get; set;}
        public List<ProjectTermResultVM> userTypeTermList { get; set; }
        public List<ProjectTermResultVM> roleTypeTermList { get; set; }
        public List<GroupRightModel> groupRights { get; set; }

        public string CompanyID { get; set; }
        public string SubModuleName { get; set; }
        public string ModuleName_Term { get; set; }
      
        public string  RoleRightJsonString { get; set; }
             
    }

    public class GroupingRightModel
    {
        public List<GroupRightModel> groupRights { get; set; }

    }
    public class GroupRightModel
    { 
        public string CompanyID { get; set; }
        public string SubModuleName { get; set; }
        public string ModuleName_Term { get; set; }

        public bool IsView { get; set; }
        public bool IsCreate { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
        public bool IsExport { get; set; }
        public List<RightsModel> rightList { get; set; }

        public bool IsDisableModule { get; set; }
        public List<RoleRightModel> assignRoleRightForMenu { get; set; }
    }

    public class RoleRightModel
    {
        public int RowNumber { get; set; }
        public string RoleRightID { get; set; }
        public string RoleID { get; set; }
        public string RightID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public bool IsView { get; set; }
        public bool IsCreate { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
        public bool IsExport { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; } 
        public string UserID { get; set; }
        public string ModuleName_Term { get; set; }
        public string SubModuleName { get; set; }
        public string FormName { get; set; }
        public string URL { get; set; }
        public string MenuName { get; set; }
        public string ParentRightID { get; set; }
        public bool IsMainMenu { get; set; } 

    }
}
