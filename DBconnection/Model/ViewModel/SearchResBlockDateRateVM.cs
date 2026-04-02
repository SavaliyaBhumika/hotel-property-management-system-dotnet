using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchResBlockDateRateVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }

    }

    public class SearchResBlockDateRateReservationIDVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }

    }

    public class ResBlockDateRateCalculate_RatesVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RateID { get; set; }
        public string RoomTypeID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
    }


}
