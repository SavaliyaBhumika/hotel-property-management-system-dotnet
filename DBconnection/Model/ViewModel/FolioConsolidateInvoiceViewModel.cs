using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class FolioConsolidateInvoiceViewModel
    {
        public FolioConsolidateInvoiceViewModel()
        {
            InvoiceDetail = new List<dynamic>();
            AmtDetail = new List<dynamic>();
            TaxDetail = new List<dynamic>();
        }
        public dynamic InvoiceDetail { get; set; }
        public List<dynamic> AmtDetail { get; set; }
        public List<dynamic> TaxDetail { get; set; }
    }
}
