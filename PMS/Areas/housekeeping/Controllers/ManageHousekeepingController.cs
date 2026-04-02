using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PMS.Areas.housekeeping.Controllers
{
    public class ManageHousekeepingController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ManageHousekeepingController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ScheduleHousekeeping()
        {
            ManageHousekeepingViewModel inputModel = new ManageHousekeepingViewModel();
            try
            {
                var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
                string companyID = allCookie["CompanyID"];
                string propertyID = allCookie["Propertyid"];


                var wingList = new SearchWingVM();
                wingList.CompanyID = companyID;
                wingList.PropertyID = propertyID;
                wingList.PageNum = 1;
                wingList.PageSize = 100;
                var apiresult = new ApiResult();


                var Getdata = clsCommon.GetEnumDescription(Enums.hkpManageHousekeepingAPIRequest.GetWingList);
                var jsonData = JsonConvert.SerializeObject(wingList, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(Getdata, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    var Response = JsonConvert.DeserializeObject<List<WingModel>>(apiresult.Data.ToString());
                    inputModel.WingList = Response;
                    //var seletewingid = inputModel.WingList.Select(c => c.WingID);
                }

                var roomType = new SearchRoomTypeModel();
                roomType.CompanyID = companyID;
                roomType.PropertyID = propertyID;
                var roomTypeapiresult = new ApiResult();

                var GetRoomtypedata = clsCommon.GetEnumDescription(Enums.hkpManageHousekeepingAPIRequest.GetRoomTypeList);
                var RoomjsonData = JsonConvert.SerializeObject(roomType, Formatting.Indented);
                roomTypeapiresult = CommonService.CallWebAPIMethod(GetRoomtypedata, RoomjsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (roomTypeapiresult.Success)
                {
                    var RoomTypeResponse = JsonConvert.DeserializeObject<List<RoomTypesModel>>(roomTypeapiresult.Data.ToString());
                    inputModel.RoomTypeList = RoomTypeResponse;
                }


                var AssignedHkp = new SearchHousekeepingVM();
                AssignedHkp.CompanyID = companyID;
                AssignedHkp.PropertyID = propertyID;
                AssignedHkp.PageNum = 1;
                AssignedHkp.PageSize = 100;
                var HkpAssignUserapiresult = new ApiResult();

                var HkpAssignUser = clsCommon.GetEnumDescription(Enums.hkpManageHousekeepingAPIRequest.GetHousekeepingList);
                var HkpAssignUserjsonData = JsonConvert.SerializeObject(AssignedHkp, Formatting.Indented);
                HkpAssignUserapiresult = CommonService.CallWebAPIMethod(HkpAssignUser, HkpAssignUserjsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (HkpAssignUserapiresult.Success)
                {
                    var AssignedHkpResponse = JsonConvert.DeserializeObject<List<dynamic>>(HkpAssignUserapiresult.Data.ToString());
                    inputModel.Assignedhousekeeping = AssignedHkpResponse;
                }


                return View(inputModel);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                return View(inputModel);
                //return View();
            }
        }


        public PartialViewResult hkpScheduleHousekeeping()
        {
            WidHousekeepingScheduleViewModel inputModel = new WidHousekeepingScheduleViewModel();

            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string propertyID = allCookie["Propertyid"];

            var roomType = new SearchRoomTypeModel();
            roomType.CompanyID = companyID;
            roomType.PropertyID = propertyID;
            var apiresult = new ApiResult();

            var GetRoomtypedata = clsCommon.GetEnumDescription(Enums.hkpManageHousekeepingAPIRequest.GetRoomTypeList);
            var RoomjsonData = JsonConvert.SerializeObject(roomType, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(GetRoomtypedata, RoomjsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                var RoomTypeResponse = JsonConvert.DeserializeObject<List<RoomTypesModel>>(apiresult.Data.ToString());
                inputModel.RoomTypeList = RoomTypeResponse;
            }
            return PartialView("_hkpScheduleHousekeeping", inputModel);
        }
        [HttpPost]
        public PartialViewResult AssignhkpSchedule(String HKPReservationID)
        {
            HkpSelectHousekeeper Model = new HkpSelectHousekeeper();
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string CompanyID = allCookie["CompanyID"];
            string PropertyID = allCookie["Propertyid"];

            var AssignedHkp = new SearchHousekeepingVM();
            AssignedHkp.CompanyID = CompanyID;
            AssignedHkp.PropertyID = PropertyID;
            AssignedHkp.PageNum = 1;
            AssignedHkp.PageSize = 100;
            var HkpAssignUserapiresult = new ApiResult();

            var HkpAssignUser = clsCommon.GetEnumDescription(Enums.hkpManageHousekeepingAPIRequest.GetHousekeepingList);
            var HkpAssignUserjsonData = JsonConvert.SerializeObject(AssignedHkp, Formatting.Indented);
            HkpAssignUserapiresult = CommonService.CallWebAPIMethod(HkpAssignUser, HkpAssignUserjsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (HkpAssignUserapiresult.Success)
            {
                var AssignedHkpResponse = JsonConvert.DeserializeObject<List<dynamic>>(HkpAssignUserapiresult.Data.ToString());
                 Model.AssignedSelectHousekeeper = AssignedHkpResponse;
                Model.AssignHouseKeeper.HKPReservationID = HKPReservationID;
                Model.AssignHouseKeeper.CompanyID = CompanyID;
                Model.AssignHouseKeeper.PropertyID = PropertyID;
            }
            return PartialView("_AssignhkpSchedule", Model);
        }
    }
}