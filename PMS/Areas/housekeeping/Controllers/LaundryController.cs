using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace PMS.Areas.housekeeping.Controllers
{
    public class LaundryController : Controller
    {
        private IOptions<AppSettingsModel> _appSetting;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LaundryController(IOptions<AppSettingsModel> appSetting, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _appSetting = appSetting;

        }

        public IActionResult List()
        {
            return View();
        }

        public IActionResult LaundryAddUpdate(string id,string CompanyId, string PropertyId, string data)
        {
            LaundryViewModel obj = new LaundryViewModel();
            var apiresult = new ApiResult();
            apiresult.Data = new LaundryViewModel();

            obj.laundry.DateOfLaundry = DateTime.Now;
            obj.laundry.DateOfReturn = DateTime.Now;
            ViewBag.lstLaundryStatusList = clsCommon.GetLaundryStatusListItems();
            if (!ModelState.IsValid)
            {
                return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
            }
            else
            {
                SearchCheckInMemberVM input = new SearchCheckInMemberVM();
                input.CompanyID = CompanyId;
                input.PropertyID = PropertyId;
                input.MemberID = null;
                input.MemberName = null;
                input.RoomNo = null;
                input.RoomType = null;
                input.ReservationNo = null;
                input.Status_Term = "CheckIn";

                var url = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.CheckInMemberList);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    ViewBag.CheckInMemberVM = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.list.ToString());
                }

                SearchItemVM item = new SearchItemVM();
                item.CompanyID = CompanyId;
                item.PropertyID = PropertyId;
                item.ItemType_Term = "Laundry";
                item.PageSize = 50;
                item.SortColumn = "Item Name";
                item.SortDirection = "asc";
                item.PageNum = 1;

                var itemurl = clsCommon.GetEnumDescription(Enums.ItemAPIRequest.GetItemList);
                var itemjsonData = JsonConvert.SerializeObject(item, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(itemurl, itemjsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    ViewBag.ItemList = JsonConvert.DeserializeObject<List<ItemModel>>(apiresult.Data.ToString());
                }

                if (!string.IsNullOrEmpty(id))
                {
                    //var apiresult = new ApiResult();
                    //apiresult.Data = new ReservationEnquiryViewModel();
                    //SearchReservationEnquiryVM input = new SearchReservationEnquiryVM();
                    //input.EnquiryID = id;

                    //var url = clsCommon.GetEnumDescription(Enums.ReservationAPIRequest.GetReservationEnquiryAllDetailsByID);
                    //var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    //apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
                    //if (apiresult.Success)
                    //{
                    //    obj = JsonConvert.DeserializeObject<ReservationEnquiryViewModel>(apiresult.Data.ToString());
                    //}

                    //SearchRateCardVM RCinput = new SearchRateCardVM();
                    //RCinput.RateType_Term = "Room Rate";
                    //RCinput.StayType_Term = obj.ReservationEnquiry.StayType_Term;
                    //RCinput.RoomTypeID = obj.ReservationEnquiry.RoomTypeID;
                    //var RateCardResult = _rateCardController.GetRatecardListDDL(RCinput, data).Data as List<RateCardModel>;
                    //if (RateCardResult != null)
                    //{
                    //    ViewBag.lstRateCard = RateCardResult.ToList();
                    //}

                    //SearchGetAllVacantRoomVM Rno = new SearchGetAllVacantRoomVM();
                    //Rno.RoomTypeID = obj.ReservationEnquiry.RoomTypeID;
                    //Rno.CheckInDate = obj.ReservationEnquiry.CheckInDate.Value;
                    //Rno.CheckOutDate = obj.ReservationEnquiry.CheckOutDate.Value;
                    //Rno.IsForTotal = false;
                    //Rno.ReservationIDs = obj.ReservationEnquiry.ReservationID;

                }
            }
            return View(obj);
        }

    }
}