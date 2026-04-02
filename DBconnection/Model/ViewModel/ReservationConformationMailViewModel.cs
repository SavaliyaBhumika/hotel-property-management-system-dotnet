using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ReservationConformationMailViewModel
    {
        public ReservationConformationMailViewModel()
        {
            reservationDetail = new List<dynamic>();
            memberDetail = new List<dynamic>();
            roomTypeRate = new List<dynamic>();
            serviceDeatail = new List<dynamic>();
        }
        public List<dynamic> reservationDetail { get; set; }
        public List<dynamic> memberDetail { get; set; }
        public List<dynamic> roomTypeRate { get; set; }
        public List<dynamic> serviceDeatail { get; set; }
    }
}
