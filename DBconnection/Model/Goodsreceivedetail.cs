using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class Goodsreceivedetail
    {
        public string GoodsreceiveddetailID { get;set;}
        public string ID { get; set; }
        public string CompanyID { get; set; }
        public string ItemID { get; set; }
        public string BillDetailID { get; set; }
        public decimal ReceivedQty { get; set; }
        public decimal OrderedQty { get; set; }

        public decimal DueQty { get; set; }
        public string LocationID { get; set; }
        public string WarehouseID { get; set; }
        public decimal ReturnQty { get; set; }
        public string BillID { get; set; }
        public string PODetailID { get; set; }
    }
}
