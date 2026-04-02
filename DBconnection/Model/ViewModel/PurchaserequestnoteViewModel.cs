using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class PurchaserequestnoteViewModel
    {
        public PurchaserequestnoteViewModel()
        {
            Purchasere  = new Purchaserequestnote();
            Purchaseredetail = new List<Purchaserequestnotedetail>();
            Locationslist = new List<ProjectTermResultVM>();
            UomList = new List<ProjectTermResultVM>();
            Itemlist = new List<ItemModel>();
            unitOfMessureList = new List<ProjectTermResultVM>();
        }
       

        public  Purchaserequestnote Purchasere { get; set; }
        public List<Purchaserequestnotedetail> Purchaseredetail { get; set; }
        public List<ProjectTermResultVM> Locationslist { get; set; }
        public List<ProjectTermResultVM> UomList { get; set; }
        public List<ItemModel> Itemlist { get; set; }
       public List<ProjectTermResultVM> unitOfMessureList { get; set; }


}

    public class purchaserequestGetList
    {
        public purchaserequestGetList()
        {
            Purchasere = new Purchaserequestnote();
            Purchaseredetail = new List<Purchaserequestnotedetail>();
        }


        public Purchaserequestnote Purchasere { get; set; }
        public List<Purchaserequestnotedetail> Purchaseredetail { get; set; }
       
    }

}
