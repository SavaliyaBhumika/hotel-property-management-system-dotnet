using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class VendorViewModel
    {
        public VendorViewModel()
        {
            Vendor = new VendorModel();
        }

        public VendorModel Vendor { get; set; }
    }
}
