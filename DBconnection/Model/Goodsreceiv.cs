using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class Goodsreceiv
    {
        public string ID { get; set; }
        public string PurchaseOrderID { get; set; }
        public string CompanyID { get; set; }
        public DateTime DateOfReceived { get; set; }
        public string ReceivedBy { get; set; }
        public bool IsApproved { get; set; }
        public DateTime ApprovedOn { get; set; }
        public string ApprovedBy { get; set; }
        public bool IsActive { get; set; }
    }
}
