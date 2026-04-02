using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class RightsModel
    {
        public string RoleRightID { get; set; }
        public string RightID{ get; set; }
        public string CompanyID{ get; set; }
        public string ModuleName_Term{ get; set; }
        public string SubModuleName{ get; set; }
        public string FormName{ get; set; }
        public string URL{ get; set; }
        public string MenuName{ get; set; }
        public string MenuDetail{ get; set; }
        public string HelpID{ get; set; }
        public string ParentRightID{ get; set; }
        public bool IsMenuOption{ get; set; }
        public bool IsMainMenu{ get; set; }
        public int ChildOrderNo{ get; set; }
        public int LevelNo{ get; set; }
        public string MenuIcon{ get; set; }
        public bool IsPopUp{ get; set; }
        public int SeqNo{ get; set; }
        public bool IsView { get; set; }
        public bool IsCreate { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; } 
        public bool IsExport { get; set; }
        public string RoleID { get; set; }
        public string UserID { get; set; }
    }
}