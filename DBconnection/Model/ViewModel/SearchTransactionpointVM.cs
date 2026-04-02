using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchTransactionpointVM : PaginationModel
    {
        public string TransactionPointID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string Location_Term { get; set; }
        public string TransactionPointName { get; set; }
        public string MapTransPointName_Term { get; set; }
    }
}
