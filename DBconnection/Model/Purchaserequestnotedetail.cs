using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class Purchaserequestnotedetail
    {
        public string PRNDetailID { get; set; }
        public string PRNID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string RequestNote { get; set; }
        public decimal Qty { get; set; }
        public string UOM_Term { get; set; }
        public string Status_Term { get; set; }
        public decimal ApprovedQty { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdateLog { get; set; }
    }
}
