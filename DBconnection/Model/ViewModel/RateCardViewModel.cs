using Common.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class RateCardViewModel
    {
        public RateCardViewModel()
        {
            ratecard = new RateCardModel();
            itemlist = new List<ItemModel>();
            roomtypelist = new List<RoomTypesModel>();
            rateservicelist = new List<RateServicesModel>();
            ratedetaillist = new List<RateCardDetailModel>();
            accountList = new List<AccountModel>();
            FrequencyTypeList = Constants.GeneralDataList.FrequencyTypeList;
            MapRatenameList = new List<ProjectTermResultVM>();
            StayTypeList = new List<ProjectTermResultVM>();
        }
        public string activeTabName { get; set; }
        public RateCardModel ratecard { get; set; }
        public List<ItemModel> itemlist { get; set; }
        public List<RoomTypesModel> roomtypelist { get; set; }
        public List<RateServicesModel> rateservicelist { get; set; }
        public List<RateCardDetailModel> ratedetaillist { get; set; }
        public List<AccountModel> accountList { get; set; }
        public List<string> FrequencyTypeList { get; set; }
        public List<ProjectTermResultVM> MapRatenameList { get; set; }
        public List<ProjectTermResultVM> StayTypeList { get; set; }
    }
}
