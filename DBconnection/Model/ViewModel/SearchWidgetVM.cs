using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchWidgetVM
    {
    }

    public class Widget_ReservationCalendar
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string RoomTypeID { get; set; }
        public string RoomID { get; set; }
        public bool IsOnlyOccupiedRooms { get; set; }
    }
}
