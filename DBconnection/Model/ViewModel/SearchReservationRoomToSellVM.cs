using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class SearchReservationRoomToSellVM
    {
       public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string RoomTypeID { get; set; }
        public bool? IsForTotal { get; set; }
        public string ReservationIDs { get; set; }
    }
}
