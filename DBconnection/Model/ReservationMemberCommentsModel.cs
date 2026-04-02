using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ReservationMemberCommentsModel
    {
        public string ResMemberCommentID { get; set; }
        public string ReservationID { get; set; }
        public string PropertyID { get; set; }
        public string MemberID { get; set; }
        public string Comment { get; set; }
        public string RefResMemberCommentID { get; set; }
        public string Comment_Term { get; set; }
        public string RoomNo { get; set; }
        public string Status_Term { get; set; }
        public int? Rate { get; set; }
        public DateTime? CommentOn { get; set; }
        public int SeqNo { get; set; }
        public int? LevelNo { get; set; }
        public string DepartmentID { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string CompanyID { get; set; }
        public MemberCommentsViewModel memberComments { get; set; }
    }

    public class MemberCommentsViewModel
    {
        public MemberCommentsViewModel()
        {
            ReservationMemberComments = new List<ReservationMemberCommentsModel>();
            ReservationMemberModel = new List<ReservationMemberModel>();
            ResMemberComment = new List<ResMemberComment>();
        }

        public List<ReservationMemberCommentsModel> ReservationMemberComments { get; set; }
        public List<ReservationMemberModel> ReservationMemberModel { get; set; }
        public List<ResMemberComment> ResMemberComment { get; set; }
    }

    public class ResMemberComment
    {
       public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string ReservationNo { get; set; }
        public string RoomNo { get; set; }
        public string ModeOfPayment_Term { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string ResMemberCommentID { get; set; }
        public string Comment_Term { get; set; }
        public string Status_Term { get; set; }
    }
}
