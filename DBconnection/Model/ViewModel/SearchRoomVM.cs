using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchRoomVM : PaginationModel
    {
        public string RoomID { get; set; }
        public string RoomTypeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RoomNo { get; set; }
        public string RefRoomID { get; }
        public string WingID { get; }
        public string FloorID { get; }
        public string BedType_Term { get; }
        public string CurrentStatus_Term { get; }
        public bool? IsAvailableOnIRS { get; }
    }

    public class SearchCalculateAllVacantRoomVM
    {
        public string RoomTypeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
    }

    public class SearchGetAllVacantRoomVM
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RoomTypeID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public bool IsForTotal { get; set; } = false;
        public string ReservationIDs { get; set; }

    }
}
