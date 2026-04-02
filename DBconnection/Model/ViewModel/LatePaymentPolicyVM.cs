using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class LatePaymentPolicyVM : PaginationModel
    {
        public string LatePaymentID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
}