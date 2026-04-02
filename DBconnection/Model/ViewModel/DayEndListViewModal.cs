using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class DayEndListViewModal
    {
        public DayEndListViewModal() {
            checkOut = new List<dynamic>();
            checkIn = new List<dynamic>();
            accomodation = new List<dynamic>();
            service = new List<dynamic>();
            acBalance = new List<dynamic>();
            balance = new DayEndBalance();
            counter = new List<dynamic>();
        }
        public List<dynamic> checkOut { get; set; }
        public List<dynamic> checkIn { get; set; }
        public List<dynamic> accomodation { get; set; }
        public List<dynamic> service { get; set; }
        public List<dynamic> acBalance { get; set; }
        public DayEndBalance balance { get; set; }
        public List<dynamic> counter { get; set; }
    }
    public class DayEndBalance
    {
        public decimal TotalCredit { get; set; }
        public decimal TotalDebit { get; set; }

    }
}
