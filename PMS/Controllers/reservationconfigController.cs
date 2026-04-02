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
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class reservationconfigController : BaseController
    {

        private ProjectTermController _projectTermController;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public reservationconfigController(ProjectTermController projectTermController, IHttpContextAccessor httpContextAccessor)
        {
            _projectTermController = projectTermController;
            _httpContextAccessor = httpContextAccessor;
        }
        public IActionResult reservationconfig()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string propertyID = allCookie["Propertyid"];

            ReservationConfigVM model = new ReservationConfigVM();
            var apiresult1 = new ApiResult();
            var roomTypeList = new ApiResult();
            var rateCardList = new ApiResult();
            List<RoomTypesModel> RoomType = new List<RoomTypesModel>();
            List<RateCardModel> RateCard = new List<RateCardModel>();


            model.CompanyID = companyID;
            model.PropertyID = propertyID;
            model.PageNum = 1;
            model.PageSize = 50;
            var response = new ReservationConfigViewModel();

             //response.DefaultMOPTerm = apiresult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.DefaultMOP_Term)).ToList();
            SearchRoomTypeModel input = new SearchRoomTypeModel();
            input.CompanyID = companyID;
            input.PropertyID = propertyID;

            var RoomtypeUrl = clsCommon.GetEnumDescription(Enums.RoomTypeAPIRequest.GetRoomTypeList);
            var RoomtypeData = JsonConvert.SerializeObject(input, Formatting.Indented);
            roomTypeList = CommonService.CallWebAPIMethod(RoomtypeUrl, RoomtypeData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            SearchRateCardVM Ratecardmodel = new SearchRateCardVM();
            Ratecardmodel.CompanyID = companyID;
            Ratecardmodel.PropertyID = propertyID;
            Ratecardmodel.PageNum = 1;
            Ratecardmodel.PageSize = 500;


            var RatecardUrl = clsCommon.GetEnumDescription(Enums.RateCardAPIRequest.GetRateCardList);
            var RatecardData = JsonConvert.SerializeObject(Ratecardmodel, Formatting.Indented);
            rateCardList = CommonService.CallWebAPIMethod(RatecardUrl, RatecardData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            var url = clsCommon.GetEnumDescription(Enums.reservationconfigAPIRequest.GetReservationConfig);
            var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
            apiresult1 = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if(apiresult1.StatusCode == 401)
            {
                ViewBag.Authorised = "UnAuthorised";
            }
            else {
                ViewBag.Authorised = "";
                if (apiresult1.Success)
                {
                    response = JsonConvert.DeserializeObject<ReservationConfigViewModel>(apiresult1.Data.ToString());
                    RoomType = JsonConvert.DeserializeObject<List<RoomTypesModel>>(roomTypeList.Data.ToString());
                    RateCard = JsonConvert.DeserializeObject<List<RateCardModel>>(rateCardList.Data.ToString());

                    apiresult1.Data = response;
                    response.DefaultMOPTerm = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.DefaultMOP_Term)).Data as List<ProjectTermResultVM>;
                    response.rateCardList = RateCard;
                    response.roomTypeList = RoomType;
                }
                else
                {
                    apiresult1.Data = response;
                    TempData["Message"] = apiresult1.Message;
                }


            }
            return View(response);

        }
    }
}