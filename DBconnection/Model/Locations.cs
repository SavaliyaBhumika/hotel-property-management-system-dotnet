using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class Locations
    {
        public string LocationID { get; set; }
        public string WarehouseID { get; set; }

        public string CompanyID { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public string LocationDetail { get; set; }
        public string Status_Term { get; set; }
    }
}
