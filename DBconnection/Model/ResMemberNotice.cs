using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ResMemberNotice
    {
        public string ResMemberNoticeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        [Required(ErrorMessage = "Reservation is Required.")]
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        [StringLength(37, ErrorMessage = "Maximum 37 characters")]
        [Required(ErrorMessage = "Notice Type is Required.")]
        public string NoticeType_Term { get; set; }
        public string NoticeIssueBy { get; set; }
        public string NoticeIssue_Term { get; set; }
        public string Note { get; set; }
        [Required(ErrorMessage = "Date Of Issue is Required.")]
        public DateTime? DateOfIssue { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string ApprovedBy { get; set; }
        public int SeqNo { get; set; }
        public bool? IsActive { get; set; }
        public string Status_Term { get; set; }
        public DateTime? ActionDate { get; set; }
        public string ActionBy { get; set; }
    }
}
