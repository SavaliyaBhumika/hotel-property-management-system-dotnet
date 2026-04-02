using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class DayEndListModal
    {
        public bool isCheckIn { get; set; }
        public bool isCheckOut { get; set; }
        public bool isAccomodation { get; set; }
        public bool isService { get; set; }
        public bool isBalance { get; set; }
        public bool isOpenCounter { get; set; }
    }
}
