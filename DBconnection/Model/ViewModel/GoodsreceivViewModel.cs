using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class GoodsreceivViewModel
    {
        public GoodsreceivViewModel()
        {
            goodsreceiv = new Goodsreceiv();
            goodsreceivedetail = new List<Goodsreceivedetail>();
            orderlist = new List<Purchaseorder>();
        }

        public Goodsreceiv goodsreceiv { get; set; }
        public List<Goodsreceivedetail> goodsreceivedetail { get; set; }
        public List<Purchaseorder> orderlist { get; set; }
    }
}
