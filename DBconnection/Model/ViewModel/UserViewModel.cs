using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class UserViewModel
    {
        public UserViewModel()
        {
            UserModel = new UserModel();
            RoleList = new List<RoleModel>();
            UserTypeTermList = new List<ProjectTermResultVM>();
            PropertyList = new List<PropertyResultVM>();
            AssignPropertyWithRole = new AssignPropertyWithRole();
            PropertyIDs = new string[] { }; //new List<string>();
            DeletededProperty = new List<string>();
        }
        public UserModel UserModel { get; set; }
        public List<RoleModel> RoleList { get; set; }
        public List<ProjectTermResultVM> UserTypeTermList { get; set; }
        public List<PropertyResultVM> PropertyList { get; set; }
        public List<string> DeletededProperty { get; set; }

        public string[] PropertyIDs { get; set; }
        public string RoleID { get; set; }

        public AssignPropertyWithRole AssignPropertyWithRole { get; set; }
        public string PropertyRoleListJSON { get; set; }
    }


    public class PropertyRole
    {
        public PropertyRole()
        {
            DeletededProperty = new List<string>();
            PropertyIDs = new List<string>();
        }
        public List<string> PropertyIDs { get; set; }
        public string UserID { get; set; }
        public string RoleID { get; set; }
        public string CompanyID { get; set; }
        public string UserType_Term { get; set; }
        public string PropertyListJSON { get; set; }
        public string UserListJSON { get; set; }
        public string PropertyRoleListJSON { get; set; }
        public string AssignBy { get; set; }

        public int? RowNo { get; set; }
        public List<UserRoleModel> UserRoleList { get; set; }
        public List<string> DeletededProperty { get; set; }

        public string RoleTypeTerm { get; set; }


    }
    public class AssignPropertyWithRole
    {
        public AssignPropertyWithRole()
        {
            RoleList = new List<RoleModel>();
            UserRoleList = new List<UserRoleModel>();
        }

        public List<RoleModel> RoleList { get; set; }
        public List<UserRoleModel> UserRoleList { get; set; }
    }
    //public class PropertyRoleAssociation
    //{

    //    public string PropertyID { get; set; }
    //    public string RoleID { get; set; }
    //    public string UserID { get; set; }
    //    public string PropertyName { get; set; }
    //}
}
