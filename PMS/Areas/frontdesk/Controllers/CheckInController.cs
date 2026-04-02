using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Common.Helpers;
using DBconnection.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;

namespace PMS.Areas.frontdesk.Controllers
{
    
    public class CheckInController : Controller
    {
        private ProjectTermController _projectTermController;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CheckInController(ProjectTermController projectTermController, IHttpContextAccessor httpContextAccessor)
        {
            _projectTermController = projectTermController;
            _httpContextAccessor = httpContextAccessor;
        }
        public IActionResult List()
        {
            return View();
        }


        public IActionResult GRCForm()
        {
            return View();
        }

        #region GRC Form
        public IActionResult PrintCheckInMember(string resMemberId, string memberID)
        {
            var printresult = new ApiResult();
            var response = new List<dynamic>();
            var memberDocument = new List<MemberDocumentModel>();

            try
            {
                var printurl = string.Format(clsCommon.GetEnumDescription(Enums.MemberAPIRequest.PrintCheckInMember), resMemberId);
                printresult = CommonService.CallWebAPIMethod(printurl, null, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (printresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
                }

                var apiresult = new ApiResult();
                apiresult.Data = new MemberDocumentModel();
                MemberDocumentModel input = new MemberDocumentModel();
                input.MemberID = memberID;

                var documenturl = clsCommon.GetEnumDescription(Enums.MemberAPIRequest.GetPrintMemberDocumentByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(documenturl, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    memberDocument = JsonConvert.DeserializeObject<List<MemberDocumentModel>>(apiresult.Data.ToString());
                    ViewBag.DocumentList = memberDocument;
                }

            }
            catch (Exception ex)
            {
                printresult.Message = ex.Message;
            }
            return View(response);
        }
        #endregion


        #region DepositLeger  Form
        public IActionResult DepositLegerList()
        {

            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            //var startDateSTR = Convert.ToString(startDate);
            //var endDateSTR = Convert.ToString(endDate);

            DepositLedgerReportViewModel depositalllist = new DepositLedgerReportViewModel();
           
            var reservatinresult = new ApiResult();

            var reserationurl = string.Format(clsCommon.GetEnumDescription(Enums.FrontDeskReportApiRequest.GetAllListforDepositLedger), startDate, endDate);
            //string concatProjectTerm = string.Concat(startDate, endDate);
            //var reserationData = JsonConvert.SerializeObject(concatProjectTerm, Newtonsoft.Json.Formatting.Indented);
            reservatinresult = CommonService.CallWebAPIMethod(reserationurl,null, clsCommon.GetEnumDescription(Enums.MethodType.Get));
            if (reservatinresult.Success)
            {
                depositalllist = JsonConvert.DeserializeObject<DepositLedgerReportViewModel>(reservatinresult.Data.ToString());
                ViewBag.reservationList = depositalllist.reservationList;
                ViewBag.memberList = depositalllist.memberList;
                ViewBag.depositList = depositalllist.depositList;
                ViewBag.roomType = depositalllist.roomType;
            }


            ViewBag.MOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.MOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }
            var accountresult = new ApiResult();

            SearchAccountVM accModel = new SearchAccountVM();
            accModel.PageNum = 1;
            accModel.PageSize = 1000;

            var accurl = clsCommon.GetEnumDescription(Enums.AccAccountAPIRequest.GetAccountList);
            var accData = JsonConvert.SerializeObject(accModel, Newtonsoft.Json.Formatting.Indented);
            accountresult = CommonService.CallWebAPIMethod(accurl, accData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (accountresult.Success)
            {
                ViewBag.AccountList = JsonConvert.DeserializeObject<List<AccountModel>>(accountresult.Data.ToString());
            }


            return View();
        }
        #endregion
    }
}