using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchContactVM : PaginationModel
    {
        public string ContactID { get; set; }
        public string CompanyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Tern { get; set; }
        public string ContactName { get; set; }
        public string PropertyID { get; set; }

    }
}
