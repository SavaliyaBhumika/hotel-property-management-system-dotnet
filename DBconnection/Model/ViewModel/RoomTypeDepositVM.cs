using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class RoomTypeDepositVM  : PaginationModel
    {
        public string RoomTypeID { get; set; }
        public string DepositID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RateID { get; set; }
    }
}