using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchBlockRoomVM : PaginationModel
    {
        public string BlockRoomID { get; set; }
        public string PropertyID { get; set; }
        public string CompanyID { get; set; }
        public string RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public string RoomID { get; set; }
        public string RoomNo { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
