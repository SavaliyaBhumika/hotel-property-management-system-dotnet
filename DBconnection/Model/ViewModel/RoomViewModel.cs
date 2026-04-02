using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class RoomViewModel
    {
        public RoomViewModel()
        {
            RoomModel = new RoomsModel();
            Roomtype = new List<RoomTypesModel>();
            WingList = new List<WingModel>();
            WingFloorList = new List<WingFloorModel>();
            AttrbuteList = new List<AttributesModel>();
            FeatureList = new List<FeaturesModel>();
            documentList = new List<DocumentResultVM>();

        }
        public RoomsModel RoomModel { get; set; }
        public List<RoomTypesModel> Roomtype { get; set; }
        public List<WingModel> WingList { get; set; }
        public List<WingFloorModel> WingFloorList { get; set; }
        public List<AttributesModel> AttrbuteList { get; set; }
        public List<FeaturesModel> FeatureList { get; set; }
        public List<DocumentResultVM> documentList { get; set; }


    }
}
