using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DBconnection.Model.ViewModel
{
    public class ReservationEnquiryViewModel
    {
        public ReservationEnquiryViewModel()
        {
            ReservationEnquiry = new ReservationEnquiryModel();
            MemBankDetail = new ReservationViewModel_MemBankDetail();
        }

        public ReservationEnquiryModel ReservationEnquiry { get; set; }
        public ReservationViewModel_MemBankDetail MemBankDetail { get; set; }
    }

}
