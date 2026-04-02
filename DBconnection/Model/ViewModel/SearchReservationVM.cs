using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchReservationVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string MemberName { get; set; }
        public string ReservationNo { get; set; }
        public string ReservationStatus_Term { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string CorporateID { get; set; }
        public string RoomNo { get; set; }
        public string RoomTypeID { get; set; }
        public string ReservationID { get; set; }
        public string DiscountID { get; set; }
         public string RateCardID { get; set; }
    }
}
