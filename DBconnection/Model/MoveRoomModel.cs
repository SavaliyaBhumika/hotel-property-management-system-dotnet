using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class MoveRoomModel
    {
        public string MooveRoomID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public DateTime? RequestedOn { get; set; }
        public string RoomID { get; set; }
        public string RoomNo { get; set; }
        public string RoomTypeID { get; set; }
        public string RequestNote { get; set; }
        public string RequestedRoomID { get; set; }
        public string RequestedRoomTypeID { get; set; }
        public string RequestedRoomNo { get; set; }
        public string RequestStatus_Term { get; set; }
        public string OldRateID { get; set; }
        public string NewRateID { get; set; }
        public int SeqNo { get; set; }
    }
}
