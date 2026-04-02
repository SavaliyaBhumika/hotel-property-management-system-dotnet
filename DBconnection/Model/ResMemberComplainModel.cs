using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ResMemberComplainModel : PaginationModel
    {
        public string ComplainID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string RoomNo { get; set; }
        public string Complain { get; set; }
        public string Title { get; set; }
        public string Status_Term { get; set; }
        public string AssignTo { get; set; }
        public DateTime? AssignOn { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ClosedOn { get; set; }
        public string ClosedBy { get; set; }
        public string ClosingNote { get; set; }
        public int SeqNo { get; set; }
        public bool? IsActive { get; set; }
        public TimeSpan? UpdateLog { get; set; }

        public string ServiceType_Term { get; set; }
    }
}
