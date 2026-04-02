using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace PMS.Areas.backoffice.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private ProjectTermController _projectTermController;

        public AccountController(ProjectTermController projectTermController,IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _projectTermController = projectTermController;
        }
        public IActionResult List()
        {
            return View();
        }

        public PartialViewResult AccountCreate(string companyId, string propertyid, string acctID, bool isNew)
        {
            //   var model = new EmailtemplateModel();
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }
            SearchAccountVM input = new SearchAccountVM();

            List<AccountModel> listFloor = new List<AccountModel>();
            var response = new AccountViewModel();
            var apiresult = new ApiResult();

            input.CompanyID = companyId;
            input.PropertyID = propertyid;
            input.AcctID = acctID;
            input.PageNum = 1;
            input.PageSize = 100;

            var url = clsCommon.GetEnumDescription(Enums.AccountDataByIDAPIRequest.GetAccountDataByID);
            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<AccountViewModel>(apiresult.Data.ToString());
                //for (var i = 0; i < response.accountTaxList.Count; i++)
                //{
                //    bool IsFind = response.accountTaxList.Where(c => c.AcctID == listFloor[i].AcctID).Any();
                //    listFloor[i].IsCheckedFloor = IsFind;
                //}


                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return PartialView("_AccountCreate", response);
        }

        //public PartialViewResult GetAccountList(SearchAccountVM input)
        //{
        //    if (string.IsNullOrEmpty(input.CompanyID))
        //    {
        //        input.CompanyID = _httpContextAccessor.HttpContext.Session.getCompanyID();
        //    }
        //    if (string.IsNullOrEmpty(input.PropertyID))
        //    {
        //        input.PropertyID = _httpContextAccessor.HttpContext.Session.getPropertyId();
        //    }

        //    var apiresult = new ApiResult();
        //    var response = new List<AccountModel>();
        //    try
        //    {
        //        apiresult = GetAccountsList(input);
        //        if (apiresult.Success)
        //        {
        //            response = apiresult.Data as List<AccountModel>;
        //        }
        //        else
        //        {
        //            apiresult.Data = response;
        //            TempData["ErrorMessage"] = apiresult.Message;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Message"] = ex.Message;
        //    }
        //    return PartialView("_GetAccountList", response);
        //}

        public JsonResult GetSubAccountData(string companyId, string propertyid, string ParentAcctGroupID, bool isNew)
        {
            //   var model = new EmailtemplateModel();

            SearchAccountVM input = new SearchAccountVM();

            List<AccountModel> listFloor = new List<AccountModel>();
            var response = new SubAccountList();
            var apiresult = new ApiResult();

            input.CompanyID = companyId;
            input.PropertyID = propertyid;
            input.ParentAcctGroupID = ParentAcctGroupID;


            var url = clsCommon.GetEnumDescription(Enums.SubAccountDataByIDAPIRequest.GetSubAccountDataByID);
            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<SubAccountList>(apiresult.Data.ToString());

                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return Json(response);
        }

        public ApiResult GetAccountsList(SearchAccountVM input)
        {
            SearchAccountVM model = new SearchAccountVM();
            model.CompanyID = input.CompanyID;
            model.PropertyID = input.PropertyID;
            model.PageNum = 1;
            model.PageSize = 100;
            var accountList = new List<AccountModel>();
            var apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.AccAccountAPIRequest.GetAccountList);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    apiresult.Data = JsonConvert.DeserializeObject<List<AccountModel>>(apiresult.Data.ToString());

                }
                return apiresult;
            }
            catch (Exception ex)
            {
                apiresult.Success = false;
                apiresult.Message = ex.Message;
                apiresult.Data = new List<AccountModel>();
                return apiresult;
            }
        }
        [HttpPost]
        public JsonResult GetAccountList()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            AccountViewModel accountViewModel = new AccountViewModel();
            int recordsTotal = 0;
            SearchAccountVM model = new SearchAccountVM();
            model.CompanyID = allCookie["CompanyID"];

            //model.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            //model.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            //model.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();

            //var start = Request.Form["start"].FirstOrDefault();
            //var draw = Request.Form["draw"].FirstOrDefault();
            //var searchValue = Request.Form["search[value]"].FirstOrDefault();
            //int skip = start != null ? Convert.ToInt32(start) : 0;
            //model.PageNum = ((int.Parse(start) / model.PageSize) + 1);

            var apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.AccountListAPIRequest.GetAccountListForAccount);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var accountData = new List<AccountModel>();
                if (apiresult.Success)
                {
                    accountData = JsonConvert.DeserializeObject<List<AccountModel>>(apiresult.Data.ToString());
                    apiresult.Data = accountData;
                }
                else
                {
                    apiresult.Data = accountData;
                    TempData["Message"] = apiresult.Message;
                }
                if (accountData.Count() > 0)
                {
                    recordsTotal = accountData.FirstOrDefault().TotalRecords;
                }

                return Json(new {  recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = accountData });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ApiResult GetAccountName(string companyID, string accName)
        {
            SearchAccountVM input = new SearchAccountVM();
            input.CompanyID = companyID;
            input.AccountPurpose_Term = accName;
            input.PageNum = 1;
            input.PageSize = 150;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.AccAccountAPIRequest.GetAccountList);
                var jsonData = JsonConvert.SerializeObject(input, Newtonsoft.Json.Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var response = new List<AccountModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<AccountModel>>(apiresult.Data.ToString());
                    apiresult.Data = response;
                    apiresult.Success = true;
                }
                return apiresult;
            }
            catch (Exception ex)
            {
                apiresult.Message = ex.Message;
                return apiresult;
            }
        }

        public IActionResult AccountTaxList()
        {
            return View();
        }
        public PartialViewResult AccountTaxCreate(string companyId, string propertyid, string acctID, bool isNew)
        {

            SearchAccountTaxVM input = new SearchAccountTaxVM();

            var response = new AccountTaxViewModel();
            var apiresult = new ApiResult();

            input.CompanyID = companyId;
            input.PropertyID = propertyid;
            input.AcctID = acctID;
            input.PageNum = 1;
            input.PageSize = 100;

            var url = clsCommon.GetEnumDescription(Enums.AccountTaxDataByIDAPIRequest.GetAccountTaxDataByID);
            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<AccountTaxViewModel>(apiresult.Data.ToString());
                if (response != null && response.account != null)
                {

                }
                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return PartialView("_AccountTaxView", response);
        }
        public IActionResult AccountLedgerReport(string companyId,string acctID,DateTime startDate,DateTime enddate)
        {

            var response = new List<AccountLedgerReportModel>();
            var apiresult = new ApiResult();
            var input = new SearchAccountLedgerReportVM() {
                CompanyID = companyId,
                AcctID = acctID,
                StartDate = startDate,
                EndDate = enddate
            };


            var url = clsCommon.GetEnumDescription(Enums.BackOfficeReportAPIRequest.AccountLedgerReport);
            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<AccountLedgerReportModel>>(apiresult.Data.ToString());
                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return View("AccountWiseReport", response);
        }
        public IActionResult listdemo()
        {
            return View();
        }
    }
}