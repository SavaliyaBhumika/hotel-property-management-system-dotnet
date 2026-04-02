using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchDepartmentModelVM : PaginationModel
    {
        public string DepartmentID { get; set; }


        [Required]
        public string CompanyID { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
    }
}
