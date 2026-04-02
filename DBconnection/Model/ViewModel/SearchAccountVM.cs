using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchAccountVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string AcctID { get; set; }
        public string AcctGroupID { get; set; }
        public string ParentAcctGroupID { get; set; }
        public string AccountPurpose_Term { get; set; }
        public string DisplayName { get; set; }
    }

    public class SearchAccountByMOPVM
    {
        public string CompanyID { get; set; }
        public string MOP_Term { get; set; }
    }
}
