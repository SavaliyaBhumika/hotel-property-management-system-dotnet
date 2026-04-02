using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchEmployeeVM : PaginationModel
    {
        public string EmployeeID { get; set; } 
        public string DisplayName { get; set; }
        public string DepartmentID { get; set; }
        public string UserID { get; set; }
    }
}
