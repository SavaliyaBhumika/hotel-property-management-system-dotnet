using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CustomerViewModel
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public string Office { get; set; }
        public int Age { get; set; }
        public DateTime StartDate { get; set; }
        public Decimal Salary { get; set; }
    }
}
