using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace DBconnection.Model
{
    public class SearchRightsVM : PaginationModel
    {
        public string RightID { get; set; }
        public string ModuleName_Term { get; set; }
        public string SubModuleName { get; set; }
        public string CompanyID { get; set; }
        public string MenuName { get; set; }
        public string RoleID { get; set; }
        public string UserID { get; set; }
        public string PropertyID { get; set; }


    }
}