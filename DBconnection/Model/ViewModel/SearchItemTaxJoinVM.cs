using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchItemTaxJoinVM : PaginationModel
    {
        public string ItemID { get; set; }
        public string ItemTaxID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
}