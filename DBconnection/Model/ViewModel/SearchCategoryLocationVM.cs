using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchCategoryLocationVM : PaginationModel
    {
        public string CategoryLocationID { get; set; }
        public string CategoryID { get; set; }
        public string TransactionPointID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
}
