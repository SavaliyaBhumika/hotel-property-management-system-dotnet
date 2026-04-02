using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchItemCategoryVM : PaginationModel
    {
        public string ItemCategoryID { get; set; }
        public string ItemID { get; set; }
        public string CategoryID { get; set; }
        public string TransactionPointID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
}
