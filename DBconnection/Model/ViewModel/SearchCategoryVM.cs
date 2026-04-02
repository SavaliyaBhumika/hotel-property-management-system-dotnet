using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchCategoryVM : PaginationModel
    {
        public string CategoryID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string CategoryName { get; set; }
        public string RefCategoryID { get; set; }
    }
}
