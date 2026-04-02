using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class DepositLedgerReportViewModel
    {
        public DepositLedgerReportViewModel()
        {
            reservationList = new List<dynamic>();
            memberList = new List<dynamic>();
            depositList = new List<DepositModel>();
            roomType = new List<RoomTypesModel>();

            InvoiceType = new List<dynamic>();
        }
        public List<dynamic> reservationList { get; set; }
        public List<dynamic> memberList { get; set; }
        public List<DepositModel> depositList { get; set; }
        public List<RoomTypesModel> roomType { get; set; }
        public List<dynamic> InvoiceType { get; set; }
    }
}
