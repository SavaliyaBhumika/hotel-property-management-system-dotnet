using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class SearchCheckInMemberVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string MemberID { get; set; }
        public string MemberName { get; set; }
        public string RoomNo { get; set; }
        public string RoomType { get; set; }
        public string ReservationNo { get; set; }
        public string Status_Term { get; set; }
    }
}
