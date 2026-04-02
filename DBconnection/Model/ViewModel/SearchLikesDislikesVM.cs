using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class SearchLikesDislikesVM : PaginationModel
    {
        public string LikeDislikeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public bool? IsLikes { get; set; }
        public string Comment { get; set; }
        public bool? IsDisLikes { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int? SeqNo { get; set; }
    }
}
