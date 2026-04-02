using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SearchProjectTermVM : PaginationModel
    {
        public string TermID { get; set; }
        public string TermCategoryID { get; set; }
         
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string TermCode { get; set; }
        public string TermName { get; set; }
        public string CategoryName { get; set; }
    }
}
