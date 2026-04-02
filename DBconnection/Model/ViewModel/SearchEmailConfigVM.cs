using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchEmailConfigVM : PaginationModel
    {
        public string EMailAccountID { get; set; }
        public string CompanyID { get; set; }
        public string EMail { get; set; }

    }
}
