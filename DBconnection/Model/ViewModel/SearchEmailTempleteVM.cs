using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchEmailTempleteVM : PaginationModel
    {
        public string EMailTemplateID { get; set; }
        public string EMailAccountID { get; set; }
        public string CompanyID { get; set; }
        public string OperationType_Term { get; set; }

    }
}
