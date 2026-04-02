using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class TicketViewModel
    {
        public TicketViewModel()
        {
            ticketModel = new TicketModel();
            ticketDetailModel = new List<TicketDetailModel>();

        }
        public TicketModel ticketModel { get; set; }
        public List<TicketDetailModel> ticketDetailModel { get; set; }

    }
}
