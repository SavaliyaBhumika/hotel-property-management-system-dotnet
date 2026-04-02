using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchRoleRightVM : PaginationModel
    {
        public string RoleID { get; set; }
        public string RightID { get; set; }
        public string CompanyID { get; set; }
    }
}
