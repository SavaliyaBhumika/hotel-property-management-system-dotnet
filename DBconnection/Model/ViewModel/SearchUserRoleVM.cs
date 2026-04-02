using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchUserRoleVM : PaginationModel
    {
        public string UserRoleID { get; set; }

        [Required]
        public string UserID { get; set; }

        public string RoleID { get; set; }

        [Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
}
