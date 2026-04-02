using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;
using PMS.Models;

namespace PMS.Controllers
{
    public class HomeController : BaseController
    {
        private object apiresult;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HomeController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

        }
        public IActionResult Index()
        {
            return View();
        }


        public PartialViewResult SwitchboardLayout(string companyID, string propertyID, string data)
        {
            GroupingRightModel responseModel = new GroupingRightModel();
            SearchRightsVM model = new SearchRightsVM();
            var response = new List<RightsModel>();
            List<RoleRightModel> input = new List<RoleRightModel>();
            List<ModuleNames> lstModules = new List<ModuleNames>();
            var apiresult = new ApiResult();
            var apiresult1 = new ApiResult();

            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;

            model.PageNum = 1;
            model.PageSize = 50;
            model.CompanyID = companyID;
            model.PropertyID = propertyID;
            model.UserID = allCookie["UserId"];


            var url = clsCommon.GetEnumDescription(Enums.RightsAPIRequest.GetModuleList);
            String GetConfigURL = string.Format(url, companyID);
            //var jsonData1 = JsonConvert.SerializeObject(companyId, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(GetConfigURL, null, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);


            var GetRightsurl = clsCommon.GetEnumDescription(Enums.RightsAPIRequest.GetRightsByID);
            var jsonData1 = JsonConvert.SerializeObject(model, Formatting.Indented);
            apiresult1 = CommonService.CallWebAPIMethod(GetRightsurl, jsonData1, clsCommon.GetEnumDescription(Enums.MethodType.Post), data);

            if (apiresult.Success)
            {
                lstModules = JsonConvert.DeserializeObject<List<ModuleNames>>(apiresult.Data.ToString());
            }

            if (apiresult1.Success)
            {
                input = JsonConvert.DeserializeObject<List<RoleRightModel>>(apiresult1.Data.ToString());
                var RightsModellist = input.GroupBy(right => right.ModuleName_Term).OrderBy(right => right.Key).Select(r => new RoleRightModel { ModuleName_Term = r.Key }).ToList();

                foreach (var item in lstModules)
                {
                    if (RightsModellist.Any(c => c.ModuleName_Term == item.ModuleName_Term))
                    {
                        item.IsDisableModule = false;
                    }
                    else
                    {
                        item.IsDisableModule = true;
                    }
                }
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return PartialView("_SwitchboardLayout", lstModules);
        }

        public PartialViewResult CounterLogin(string companyID, string propertyID, string module)
        {
            CounterModel model = new CounterModel();
            model.CompanyID = companyID;
            model.PropertyID = propertyID;
            model.Location_Term = module;

            var Result = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.GetAllAvailableCounters),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
            var response = new List<CounterModel>();
            if (Result.Success && Result.Data.Count > 0)
            {
                response = JsonConvert.DeserializeObject<List<CounterModel>>(Result.Data.ToString());
            }

            if (Result.StatusCode == 401)
            {
                ViewBag.Authorised = "UnAuthorised";
            }
            else {
                ViewBag.Authorised = "";
            }

            return PartialView("_CounterLogin", response);
        }

        public IActionResult UnAuthorized()
        {
            return View();

        }

        public PartialViewResult CloseCounter(string counterId,string userId = null)
        {
            SearchCloseCounterVM model = new SearchCloseCounterVM();
            model.CounterID = counterId;
            model.UserID = userId;

            var Result = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.GetCloseCountersDetail),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
            var response = new CloseCounterViewModel();
            if (Result.Success)
            {
                response = JsonConvert.DeserializeObject<CloseCounterViewModel>(Result.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.UserName = allCookie["UserName"];
            ViewBag.conterId = counterId;

            return PartialView("_CloseCounter", response);
        }
        public PartialViewResult CloseCounterDetailByType(string code,string accountname,string counterId)
        {
            SearchCloseCounterVM model = new SearchCloseCounterVM();
            model.CounterID = counterId;
            model.Code = code;
            model.AccountName = accountname;

            var Result = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.GetCloseCountersDetailByType),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
            var response = new List<dynamic>();
            if (Result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(Result.Data.ToString());
            }

            return PartialView("_CloseCounterDetailByType", response);
        }
        public PartialViewResult CloseCounterDetailReport(string data,string loginTime,string counterNo,string counterId)
        {
            SearchCloseCounterHistoryVM model = new SearchCloseCounterHistoryVM();
            model.CounterID = counterId;

            var Result = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.GetCloseCountersDetailReport),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
            var response = new List<dynamic>();
            if (Result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(Result.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.UserName = allCookie["UserName"];
            //ViewBag.PropertyName = HttpContext.Session.getPropertyName();
            //ViewBag.UserName = HttpContext.Session.getDisplayUserName();
            ViewBag.logintime = loginTime;
            ViewBag.counterno = counterNo;
            ViewBag.counterId = counterId;
            return PartialView("_CloseCounterDetailReport", response);
        }

        public PartialViewResult CloseCounterDetailReportPrint(string data, string loginTime, string counterNo, string counterId)
        {
            SearchCloseCounterHistoryVM model = new SearchCloseCounterHistoryVM();
            model.CounterID = counterId;

            var Result = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.GetCloseCountersDetailReport),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
            var response = new List<dynamic>();
            if (Result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(Result.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.UserName = allCookie["UserName"];
            //ViewBag.PropertyName = HttpContext.Session.getPropertyName();
            //ViewBag.UserName = HttpContext.Session.getDisplayUserName();
            ViewBag.logintime = loginTime;
            ViewBag.counterno = counterNo;
            ViewBag.counterId = counterId;
            return PartialView("_CloseCounterDetailReportPrint", response);
        }
        public PartialViewResult CloseCounterHistory(string data, string CounterId,string loginTime,string counterNo)
        {
            SearchCloseCounterHistoryVM model = new SearchCloseCounterHistoryVM();
            model.CounterID = CounterId;//"4be6c74d-cffd-11eb-9c2a-1866da8a03e9";
            model.CounterCloseID = null;

            var Result = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.CloseCountersHistory),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
            var response = new List<dynamic>();
            if (Result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(Result.Data.ToString());
            }

            var summaryResult = CommonService.CallWebAPIMethod(string.Format(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.CloseCountersSummary),response[0].CounterCloseID),
                    null,
                    clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
            var responseSummary = new List<dynamic>();
            if (summaryResult.Success)
            {
                responseSummary = JsonConvert.DeserializeObject<List<dynamic>>(summaryResult.Data.ToString());
            }
            ViewBag.counterDetail = response;
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.UserName = allCookie["UserName"];
            //ViewBag.UserName = HttpContext.Session.getDisplayUserName();
            //ViewBag.PropertyName = HttpContext.Session.getPropertyName();
            ViewBag.logintime = loginTime;
            ViewBag.counterno = counterNo;
            ViewBag.counterId = CounterId;
            return PartialView("_CloseCounterHistory", responseSummary);
        }

        public PartialViewResult CloseCounterHistoryPrint(string data, string CounterId, string loginTime, string counterNo,string counterCloseId)
        {
            SearchCloseCounterHistoryVM model = new SearchCloseCounterHistoryVM();
            model.CounterID = CounterId;//"4be6c74d-cffd-11eb-9c2a-1866da8a03e9";
            model.CounterCloseID = null;

            var Result = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.CloseCountersHistory),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
            var response = new List<dynamic>();
            if (Result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(Result.Data.ToString());
            }

            var summaryResult = CommonService.CallWebAPIMethod(string.Format(clsCommon.GetEnumDescription(Enums.CounterAPIRequest.CloseCountersSummary), counterCloseId),
                    null,
                    clsCommon.GetEnumDescription(Enums.MethodType.Post), data);
            var responseSummary = new List<dynamic>();
            if (summaryResult.Success)
            {
                responseSummary = JsonConvert.DeserializeObject<List<dynamic>>(summaryResult.Data.ToString());
            }
            ViewBag.counterDetail = response;
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.UserName = allCookie["UserName"];
            //ViewBag.UserName = HttpContext.Session.getDisplayUserName();
            //ViewBag.PropertyName = HttpContext.Session.getPropertyName();
            ViewBag.logintime = loginTime;
            ViewBag.counterno = counterNo;
            ViewBag.counterId = CounterId;
            return PartialView("_CloseCounterHistoryPrint", responseSummary);
        }
    }
}
