using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchResserviceListVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
    }

    public class SearchResserviceListReservationIDVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }

    }

    public class ResserviceListCalculate_Service_RatesVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RateID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string RoomTypeID { get; set; }
    }
    public class SearchServicesAndPackagesItemDetailsVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string Type { get; set; }
        public string ItemRateID { get; set; }
        public int QTY { get; set; }
        public DateTime Date { get; set; }
    }
    public class Resservatio_MonthalyExtendVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string RateID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string RoomTypeID { get; set; }
    }
}
