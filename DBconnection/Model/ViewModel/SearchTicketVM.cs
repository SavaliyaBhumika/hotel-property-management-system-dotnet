using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchTicketVM : PaginationModel
    {
        public string TicketID { get; set; }
        public string TicketDetailID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string Location_Term { get; set; }
        public string Status_Term { get; set; }

    }
}
