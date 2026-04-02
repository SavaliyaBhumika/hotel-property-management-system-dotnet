using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class FolioViewModel
    {
        public FolioViewModel()
        {
            folio = new FolioModel();
            quickpostAccountlist = new List<ReservationTransaction_QuickPostInAccount>();
            quickpostServicelist = new List<ReservationTransaction_QuickPostInService>();
            paymentReceived = new ReservationTransaction_PaymentReceived();
            Accountlist = new List<AccountModel>();
            Itemlist = new List<ItemModel>();
            Paymentlist = new List<AccountModel>();
        }
        public FolioModel folio { get; set; }
        public List<ReservationTransaction_QuickPostInAccount> quickpostAccountlist { get; set; }
        public List<ReservationTransaction_QuickPostInService> quickpostServicelist { get; set; }
        public ReservationTransaction_PaymentReceived paymentReceived { get; set; }
        public List<AccountModel> Accountlist { get; set; }
        public List<ItemModel> Itemlist { get; set; }
        public List<AccountModel> Paymentlist { get; set; }
    }
}
