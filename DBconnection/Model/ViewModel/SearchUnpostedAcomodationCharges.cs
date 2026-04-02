using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchUnpostedserviceCharges
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string RoomID { get; set; }
        public string FolioID { get; set; }
        public string ReservationID { get; set; }

    }
}
