using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace DBconnection.Model
{
    public class RoomTypeViewModel : RoomTypesModel
    {
        public RoomTypeViewModel()
        {
            MapRoomtypeName = new List<ProjectTermResultVM>();
            bedType = new List<ProjectTermResultVM>();
            Deposit = new List<DepositModel>();
            DepositList = new List<RoomTypeDepositModel>();
            documentList = new List<DocumentResultVM>();
        }
        public List<ProjectTermResultVM> MapRoomtypeName { get; set; }
        public List<ProjectTermResultVM> bedType { get; set; }
        public List<DepositModel> Deposit { get; set; }
        public List<RoomTypeDepositModel> DepositList { get; set; }
        public List<DocumentResultVM> documentList { get; set; }
    }

}
