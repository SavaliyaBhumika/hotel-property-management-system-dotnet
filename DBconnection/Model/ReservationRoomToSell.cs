using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
   public class ReservationRoomToSell
    {
        public string RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public int Beds { get; set; }
        public int Occupied { get; set; }
        public int Vacant { get; set; }


        //public string CompanyID { get; set; }
        //public string PropertyID { get; set; }
       
        //public DateTime CheckInDate { get; set; }
        //public DateTime CheckOutDate { get; set; }
        //public Boolean IsForTotal { get; set; }
        //public string ReservationIDs { get; set; }
        //public int Blocked { get; set; }
        //public bool? IsActive { get; set; }
        //public DateTime? UpdateLog { get; set; }
        //public DateTime? CreatedOn { get; set; }
        //public string CreatedBy { get; set; }
        //public DateTime? UpdatedOn { get; set; }
        //public string UpdatedBy { get; set; }
        //public int OrderNo { get; set; }
        //public bool? IsSynch { get; set; }
        //public DateTime? SynchOn { get; set; }

    }
}
