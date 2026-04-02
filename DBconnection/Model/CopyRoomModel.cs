using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CopyRoomModel
    {
        public CopyRoomModel()
        {
            RoomModel = new List<RoomsModel>();
        }
        public List<RoomsModel> RoomModel { get; set; }
        public string RoomId { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string FromRoomNo { get; set; }
        public string ToRoomNo { get; set; }
        public bool IsAttributeSelected { get; set; }
        public bool IsFeatureSelected { get; set; }
    }
}
