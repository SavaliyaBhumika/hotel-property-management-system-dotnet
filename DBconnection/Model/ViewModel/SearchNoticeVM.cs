using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class SearchNoticeVM : PaginationModel
    {
        public string ResMemberNoticeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string NoticeType_Term { get; set; }
        public DateTime? DateOfIssue { get; set; }
        public DateTime? ActionDate { get; set; }
        public string ReservationNo { get; set; }
        public string Status_Term { get; set; }
        public string RoomNo { get; set; }
    }
}
