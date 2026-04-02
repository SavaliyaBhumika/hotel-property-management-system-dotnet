using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class PrintFolioStatementViewModel
    {
        public PrintFolioStatementViewModel()
        {
            chargesList = new List<dynamic>();
            taxList = new List<dynamic>();
            paymentList = new List<dynamic>();
        }

        public List<dynamic> chargesList { get; set; }
        public List<dynamic> taxList { get; set; }
        public List<dynamic> paymentList { get; set; }
    }
}
