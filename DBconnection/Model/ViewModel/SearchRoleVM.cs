using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchRoleVM : PaginationModel
    {
        public string RoleID { get; set; }
        public string UserType_Term { get; set; }
        public string RoleType_Term { get; set; } 
        public string RoleName { get; set; } 
    }
}
