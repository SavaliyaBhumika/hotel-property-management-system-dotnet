using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchReservationEnquiryVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string InquiryNo { get; set; }
        public string MemberName { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public string RoomTypeID { get; set; }
        public string EnquiryID { get; set; }
    }
}
