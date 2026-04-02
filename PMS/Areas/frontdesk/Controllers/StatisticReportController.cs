using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static DBconnection.Model.OccupancyReportViewModel;

namespace PMS.Areas.frontdesk.Controllers
{
    public class StatisticReportController : Controller
    {
        private ProjectTermController _projectTermController;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public StatisticReportController(ProjectTermController projectTermController, IHttpContextAccessor httpContextAccessor)
        {
            _projectTermController = projectTermController;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult DailyCollectionReport(DateTime startDate, DateTime endDate)
        {
            var printresult = new ApiResult();
            var response = new DailyCollectionReport();

            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.StartDate = startDate;
            printModel.EndDate = endDate;

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.DailyCollectionReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<DailyCollectionReport>(printresult.Data.ToString());
            }

            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");

            return View(response);
        }
        public IActionResult DailyIncomeReport(DateTime startDate, DateTime endDate)
        {
            var printresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.StartDate = DateTime.Now;
            printModel.EndDate = DateTime.Now;

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.DailyIncomeReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];

            return View(response);
        }
        public IActionResult MonthlyCollectionReport(DateTime startDate, DateTime endDate)
        {
            var printresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.StartDate = startDate;
            printModel.EndDate = endDate;

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.MonthlyCollectionReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];

            return View(response);
        }
        public IActionResult MonthlyIncomeReport(DateTime startDate, DateTime endDate)
        {
            var printresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.StartDate = startDate;
            printModel.EndDate = endDate;

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.MonthlyIncomeReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];

            return View(response);
        }

        public IActionResult RoomReservetionByRoomReport(DateTime startDate, DateTime endDate, string roomTypeId)
        {
            var printresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.StartDate = startDate;
            printModel.EndDate = endDate;
            printModel.RoomTypeID = roomTypeId;

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.RoomReservetionByRoomReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];

            return View(response);
        }
        public IActionResult ReservetionStatusSummary()
        {
            var printresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.StartDate = DateTime.Now;

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.ReservetionStatusSummaryReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];

            return View(response);
        }
        public IActionResult DepositLedgerReport(string reservationId, string memberId, string MOPType, string acctId, string depositId, DateTime startDate, DateTime endDate)
        {
            var printresult = new ApiResult();
            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.ReservationID = reservationId;
            printModel.MemberID = memberId;
            printModel.MOPType_Term = MOPType;
            printModel.MOPAcctID = acctId;
            printModel.DepositID = depositId;
            printModel.StartDate = startDate;
            printModel.EndDate = endDate;

            var response = new List<dynamic>();

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.DepositLedgerReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");
            ViewBag.mop = printModel.MOPType_Term;
            return View(response);
        }
        public IActionResult DepositAllListReport(string reservationId, string memberId, string MOPType, string acctId, string depositId, DateTime startDate, DateTime endDate)
        {
            var printresult = new ApiResult();
            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.ReservationID = reservationId;
            printModel.MemberID = memberId;
            printModel.MOPType_Term = MOPType;
            printModel.MOPAcctID = acctId;
            printModel.DepositID = depositId;
            printModel.StartDate = startDate;
            printModel.EndDate = endDate;

            var response = new List<dynamic>();

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.DepositAllListReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];

            return View(response);
        }
        public IActionResult RoomMonthlyChartReport(string roomtypeId, string bedType, DateTime startDate, DateTime endDate)
        {
            var printresult = new ApiResult();
            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.RoomTypeID = roomtypeId;
            printModel.BedType = bedType;
            printModel.StartDate = startDate;
            printModel.EndDate = endDate;

            var response = new List<dynamic>();

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.RoomMonthlyChartReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];

            return View(response);
        }
        public IActionResult RoomReservationChartReport(DateTime startDate)
        {
            //var printresult = new ApiResult();
            //SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            //printModel.RoomTypeID = roomtypeId;
            //printModel.StartDate = startDate;
            //printModel.EndDate = endDate;

            //var response = new List<dynamic>();

            //var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.ReservationChartbyRoomReport);
            //var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            //printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            //if (printresult.Success)
            //{
            //    response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            //}
            ViewBag.monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(startDate.Month);
            ViewBag.year = startDate.Year;
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];

            return View();
        }
        public IActionResult DetailLedgerReport(string accountName, string acctId,DateTime startDate, DateTime endDate)
        {
            var printresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport printModel = new SearchFrontDeskReport();
            printModel.MOPAcctID = acctId;
            printModel.StartDate = startDate;
            printModel.EndDate = endDate;

            var printurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.DetailLedgerReport);
            var printData = JsonConvert.SerializeObject(printModel, Newtonsoft.Json.Formatting.Indented);
            printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (printresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(printresult.Data.ToString());
            }

            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");
            ViewBag.AccountName = accountName;
            ViewBag.AccountId = acctId;

            return View(response);
        }

        public PartialViewResult OtherStatisticReport()
        {
            ViewBag.MOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.MOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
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

            ViewBag.ReportList = Constants.StatisticReportList;
            ViewBag.BedList = Constants.BedList;
            return PartialView("_OtherStatisticReport");
        }

        public IActionResult RatecollectionReport(DateTime startDate, DateTime endDate, string reservationId, string memberId, string InvoiceID)
        {
            var Ratecollectionresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport RateModel = new SearchFrontDeskReport();
            RateModel.StartDate = startDate;
            RateModel.EndDate = endDate;
            RateModel.ReservationID = reservationId;
            RateModel.MemberID = memberId;
            RateModel.InvoiceID = InvoiceID;


            var Rateurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.RentCollectionReport);
            var RateData = JsonConvert.SerializeObject(RateModel, Newtonsoft.Json.Formatting.Indented);
            Ratecollectionresult = CommonService.CallWebAPIMethod(Rateurl, RateData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (Ratecollectionresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(Ratecollectionresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");
            return View(response);
        }
        public IActionResult TaxCollectionReport(DateTime startDate, DateTime endDate)
        {
            var TaxCollectionresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport TaxCollectionModel = new SearchFrontDeskReport();
            TaxCollectionModel.StartDate = startDate;
            TaxCollectionModel.EndDate = endDate;


            var TaxCollectionModelurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.TaxCollectionReport);
            var TaxCollectionModelData = JsonConvert.SerializeObject(TaxCollectionModel, Newtonsoft.Json.Formatting.Indented);
            TaxCollectionresult = CommonService.CallWebAPIMethod(TaxCollectionModelurl, TaxCollectionModelData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (TaxCollectionresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(TaxCollectionresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");
            return View(response);
        }

        public IActionResult DepositRefundReport(DateTime startDate, DateTime endDate, string reservationId, string memberId)
        {
            var DepositRefundresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport TaxCollectionModel = new SearchFrontDeskReport();
            TaxCollectionModel.ReservationID = reservationId;
            TaxCollectionModel.MemberID = memberId;
            TaxCollectionModel.StartDate = startDate;
            TaxCollectionModel.EndDate = endDate;


            var DepositRefundModelurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.DepositRefundReport);
            var DepositRefundModelData = JsonConvert.SerializeObject(TaxCollectionModel, Newtonsoft.Json.Formatting.Indented);
            DepositRefundresult = CommonService.CallWebAPIMethod(DepositRefundModelurl, DepositRefundModelData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (DepositRefundresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(DepositRefundresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");
            return View(response);
        }

        public IActionResult OccupancyReport(DateTime startDate, string reservationId, string memberId,string memberName)
        {
            var Occupancyreportresult = new ApiResult();
            var response = new OccupancyReportViewModel();

            SearchFrontDeskReport OccupancyReportModel = new SearchFrontDeskReport();
            OccupancyReportModel.ReservationID = reservationId;
            OccupancyReportModel.MemberID = memberId;
            OccupancyReportModel.StartDate = startDate;

            var OccupancyModelurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.OccupancyChartReport);
            var OccupancyModelData = JsonConvert.SerializeObject(OccupancyReportModel, Newtonsoft.Json.Formatting.Indented);
            Occupancyreportresult = CommonService.CallWebAPIMethod(OccupancyModelurl, OccupancyModelData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (Occupancyreportresult.Success)
            {
                response = JsonConvert.DeserializeObject<OccupancyReportViewModel>(Occupancyreportresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.GuestName = memberName;
            ViewBag.ReservationId = reservationId;
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            return View(response);
        }

        public IActionResult IncomeReport(DateTime startDate, DateTime endDate)
        {
            var Incomeresult = new ApiResult();
            var response = new IncomeReportReportViewModel();

            SearchFrontDeskReport RateModel = new SearchFrontDeskReport();
            RateModel.StartDate = startDate;
            RateModel.EndDate = endDate;

            var Incomeurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.IncomeReport);
            var IncomeData = JsonConvert.SerializeObject(RateModel, Newtonsoft.Json.Formatting.Indented);
            Incomeresult = CommonService.CallWebAPIMethod(Incomeurl, IncomeData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (Incomeresult.Success)
            {
                response = JsonConvert.DeserializeObject<IncomeReportReportViewModel>(Incomeresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");
            return View(response);
            
        }

        public IActionResult MonthlyCollectionDetailReport(DateTime startDate, DateTime endDate)
        {
            var Monthlyresult = new ApiResult();
            var response = new List<dynamic>();

            SearchFrontDeskReport MonthlyModel = new SearchFrontDeskReport();
            MonthlyModel.StartDate = startDate;
            MonthlyModel.EndDate = endDate;

            var Monthlyurl = clsCommon.GetEnumDescription(Enums.FrontDeskReportAPIRequest.MonthlyCollectionDetailReport);
            var monthlyData = JsonConvert.SerializeObject(MonthlyModel, Newtonsoft.Json.Formatting.Indented);
            Monthlyresult = CommonService.CallWebAPIMethod(Monthlyurl, monthlyData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            if (Monthlyresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(Monthlyresult.Data.ToString());
            }
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            List<string> KeyList = new List<string>();
            foreach (var Data in response[0])
            {
                KeyList.Add(Data.Name);
            }
            ViewBag.KeyList = KeyList;
            ViewBag.PropertyName = allCookie["PropertyName"];
            ViewBag.StartDate = startDate.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.ToString("yyyy-MM-dd");

            return View(response);
        }

    }
}