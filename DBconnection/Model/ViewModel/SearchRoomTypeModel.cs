using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class SearchRoomTypeModel
    {
        public string RoomTypeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RoomTypeName { get; set; }
        public string MapRoomTypeName_Term { get; set; }
        public string BedType_Term { get; set; }

    }
}
