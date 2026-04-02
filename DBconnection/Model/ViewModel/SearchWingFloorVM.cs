using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchWingFloorVM : PaginationModel
    {
        public string WingID { get; set; }
        public string FloorID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
}
