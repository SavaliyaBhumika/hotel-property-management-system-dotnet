using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class FolioInvoicePaymaentViewModel
    {
        public FolioInvoicePaymaentViewModel()
        {
            folioInvoicePayment = new List<FolioInvoicePayment>();
            paymentModel = new ReservationTransaction_PaymentReceived();
        }
        public List<FolioInvoicePayment> folioInvoicePayment { get; set; }
        public ReservationTransaction_PaymentReceived paymentModel { get; set; }
    }
}
