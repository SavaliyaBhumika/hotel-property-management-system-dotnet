using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class PurchaseorderViewModel
    {
        public PurchaseorderViewModel()
        {
            Pro = new Purchaseorder();
            Prodetail = new List<Purchaseorderdetail>();
            Itemlist = new List<ItemModel>();
            VendorsNameList = new List<Vendors>();
        }

        public Purchaseorder Pro { get; set; }
        public List<Purchaseorderdetail> Prodetail { get; set; }
        public List<ItemModel> Itemlist { get; set; }
        public List<Vendors> VendorsNameList { get; set; }
        public decimal ItemTotal { get; set; }


        public class PurchaseorderGetListByid
        {
            public PurchaseorderGetListByid()
            {
                Pro = new Purchaseorder();
                Prodetail = new List<Purchaseorderdetail>();
            }


            public Purchaseorder Pro { get; set; }
            public List<Purchaseorderdetail> Prodetail { get; set; }
        }
    }
}
