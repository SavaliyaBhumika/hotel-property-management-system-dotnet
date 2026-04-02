using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class MiscExpenseBillViewModel
    {
        public MiscExpenseBillViewModel()
        {
            misGeneralBil = new MiscExpenseBill();
            GeneraExpensebillDetail = new List<MiscExpenseBillDetail>();
            expensebillpaymen = new MiscExpenseBillPayment();
           VendorsNameList = new List<Vendors>();
           
            //AccounteList = new List<AccountModel>();
            // Paymentlist = new List<AccountModel>();
        }

        public MiscExpenseBill misGeneralBil { get; set; }
        public List<MiscExpenseBillDetail> GeneraExpensebillDetail { get; set; }
        public MiscExpenseBillPayment expensebillpaymen { get; set; }
       public List<Vendors> VendorsNameList { get; set; }

        public decimal ItemTotal { get; set; }
        // public List<AccountModel> AccounteList { get; set; }
        //public List<AccountModel> Paymentlist { get; set; }
    }
}
