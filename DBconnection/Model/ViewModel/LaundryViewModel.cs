using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class LaundryViewModel
    {
        public LaundryViewModel()
        {
            laundry = new ResMemberLaundryModel();
            laundryDetail = new ResMemberLaundry_DetailModel();
        }

        public ResMemberLaundryModel laundry { get; set; }
        public ResMemberLaundry_DetailModel laundryDetail { get; set; }

    }
}
