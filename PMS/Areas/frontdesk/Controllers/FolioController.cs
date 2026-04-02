using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;
using DBconnection.Helpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace PMS.Areas.frontdesk.Controllers
{
    public class FolioController : Controller
    {
        private ProjectTermController _projectTermController;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public FolioController(ProjectTermController projectTermController, IHttpContextAccessor httpContextAccessor)
        {
            _projectTermController = projectTermController;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult List()
        {
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", "").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            return View();
        }

        public IActionResult ViewFolio(string data, string folioId, string reservationId, string folioName, string memberId, string roomId)
        {
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", data).Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }
            ViewBag.folioId = folioId;
            ViewBag.reservationId = reservationId;
            ViewBag.folioName = folioName;
            ViewBag.memberId = memberId;
            ViewBag.roomId = roomId;
            return View();
        }

        public PartialViewResult FolioBookDetail(string bookId)
        {
            var response = new List<FolioBookDetailViewModel>();
            var apiresult = new ApiResult();


            var url = string.Format(clsCommon.GetEnumDescription(Enums.FolioAPIRequest.GetFolioBookDetail), bookId);
            apiresult = CommonService.CallWebAPIMethod(url, null, clsCommon.GetEnumDescription(Enums.MethodType.Get));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<FolioBookDetailViewModel>>(apiresult.Data.ToString());
                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return PartialView("_FolioBookDetail", response);
        }

        public PartialViewResult FolioTransactionAction(string folioDetail, string type)
        {
            var response = JsonConvert.DeserializeObject<ViewFolioViewModel>(folioDetail);
            ViewBag.FolioDetail = response;
            ViewBag.type = type;

            return PartialView("_FolioTransactionAction");
        }

        public PartialViewResult FolioDepositModelPopup(string token, string folioDetail, string type)
        {
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", token).Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            var response = JsonConvert.DeserializeObject<SearchFolioTransactionVoidVM>(folioDetail);
            ViewBag.FolioDetail = response;
            ViewBag.type = type;

            return PartialView("_FolioDepositModelPopup");
        }

        public IActionResult PrintFolioStatement(string folioId, string reservationId, DateTime startDate, DateTime endDate)
        {
                SearchFolioAllTransactioVM model = new SearchFolioAllTransactioVM();
            model.FolioID = folioId;
            model.ReservationID = reservationId;
            var folioDetailresult = new ApiResult();
            var printresult = new ApiResult();
            var response = new PrintFolioStatementViewModel();
            try
            {
                var folioDetailurl = clsCommon.GetEnumDescription(Enums.FolioAPIRequest.GetFolioDetail);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                folioDetailresult = CommonService.CallWebAPIMethod(folioDetailurl, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (folioDetailresult.Success)
                {
                    ViewBag.folioDetail = JsonConvert.DeserializeObject<dynamic>(folioDetailresult.Data.ToString());

                }

                SearchFolioPrintStatement printModel = new SearchFolioPrintStatement();
                printModel.FolioID = folioId;
                printModel.ReservationID = reservationId;
                printModel.StartDate = startDate;
                printModel.EndDate = endDate;

                var printurl = clsCommon.GetEnumDescription(Enums.FolioAPIRequest.PrintFolioStatement);
                var printData = JsonConvert.SerializeObject(printModel, Formatting.Indented);
                printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (printresult.Success)
                {
                    response = JsonConvert.DeserializeObject<PrintFolioStatementViewModel>(printresult.Data.ToString());
                }
                var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
                ViewBag.PropertyName = allCookie["PropertyName"];
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
            }
            return View(response);
        }

        public PartialViewResult PostAccommodationCharge(string token, string folioId, string reservationId, string roomId, DateTime startDate, DateTime endDate, string counterId)
        {
            var result = new ApiResult();
            var response = new List<dynamic>();

            SearchUnpostedserviceCharges model = new SearchUnpostedserviceCharges();
            model.FolioID = folioId;
            model.ReservationID = reservationId;
            model.CheckInDate = startDate;
            model.CheckOutDate = endDate;
            model.RoomID = roomId;

            var url = clsCommon.GetEnumDescription(Enums.WidgetAPIRequest.GetUnPostedAcomodationChargesList);
            var Data = JsonConvert.SerializeObject(model, Formatting.Indented);
            result = CommonService.CallWebAPIMethod(url, Data, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
            if (result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            }
            ViewBag.reservationId = reservationId;
            ViewBag.counterId = counterId;

            return PartialView("_PostAccommodationCharge", response);
        }
        public PartialViewResult PostServiceCharge(string token, string folioId, string reservationId, string roomId, DateTime startDate, DateTime endDate, string counterId)
        {
            var result = new ApiResult();
            var itemResult = new ApiResult();
            var itemModel = new SearchItemVM();
            var response = new List<dynamic>();
            var responseItem = new List<ItemModel>();

            SearchUnpostedserviceCharges model = new SearchUnpostedserviceCharges();
            model.FolioID = folioId;
            model.ReservationID = reservationId;
            model.CheckInDate = startDate;
            model.CheckOutDate = endDate;
            model.RoomID = null;

            var url = clsCommon.GetEnumDescription(Enums.WidgetAPIRequest.GetUnPostedserviceChargesList);
            var Data = JsonConvert.SerializeObject(model, Formatting.Indented);
            result = CommonService.CallWebAPIMethod(url, Data, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
            if (result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            }
            itemModel.PageNum = 1;
            itemModel.PageSize = 100;
            var Itemurl = clsCommon.GetEnumDescription(Enums.ItemAPIRequest.GetItemList);
            var ItemData = JsonConvert.SerializeObject(itemModel, Formatting.Indented);
            itemResult = CommonService.CallWebAPIMethod(Itemurl, ItemData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
            if (result.Success)
            {
                responseItem = JsonConvert.DeserializeObject<List<ItemModel>>(itemResult.Data.ToString());
            }
            var listItem = responseItem.Select(c => new
            {
                ItemID = c.ItemID,
                ItemName = c.ItemName,
            }).ToList();
            ViewBag.ItemList = listItem;
            ViewBag.reservationId = reservationId;
            ViewBag.folioId = folioId;
            ViewBag.roomId = roomId;
            ViewBag.counterId = counterId;


            return PartialView("_PostServiceCharge", response);
        }
        public PartialViewResult FolioInvoice()
        {

            return PartialView("_FolioInvoice");
        }
        public IActionResult FolioInvoiceHistory(string token,string folioId, string reservationId, string folioName, string memberId, string roomId)
        {
            var result = new ApiResult();
            var response = new List<dynamic>();

            SearchFolioInvoiceList model = new SearchFolioInvoiceList();
            model.ReservationID = reservationId;

            var url = clsCommon.GetEnumDescription(Enums.FolioAPIRequest.FolioInvoiceList);
            var Data = JsonConvert.SerializeObject(model, Formatting.Indented);
            result = CommonService.CallWebAPIMethod(url, Data, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
            if (result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            }

            ViewBag.folioId = folioId;
            ViewBag.reservationId = reservationId;
            ViewBag.folioName = folioName;
            ViewBag.memberId = memberId;
            ViewBag.roomId = roomId;
            return View("FolioInvoiceHistory", response);
        }
        public IActionResult FolioInvoicePayment(string token, string folioId, string reservationId, string folioName, string memberId, string roomId)
        {
            var result = new ApiResult();
            var response = new List<dynamic>();

            SearchFolioInvoiceList model = new SearchFolioInvoiceList();
            model.ReservationID = reservationId;

            var url = clsCommon.GetEnumDescription(Enums.FolioAPIRequest.FolioInvoiceList);
            var Data = JsonConvert.SerializeObject(model, Formatting.Indented);
            result = CommonService.CallWebAPIMethod(url, Data, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
            if (result.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(result.Data.ToString());
            }

            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", "").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            ViewBag.folioId = folioId;
            ViewBag.reservationId = reservationId;
            ViewBag.folioName = folioName;
            ViewBag.memberId = memberId;
            ViewBag.roomId = roomId;
            return View("FolioInvoicePayment", response);
        }

        //public IActionResult PrintFolioInvoice(string folioId, string reservationId, DateTime startDate, DateTime endDate)
        //{
        //    SearchFolioInvoiceList model = new SearchFolioInvoiceList();
        //    model.CompanyID = companyId;
        //    model.ReservationID = reservationId;

        //    SearchFolioAllTransactioVM folioDetailmodel = new SearchFolioAllTransactioVM();
        //    model.FolioID = folioId;
        //    model.ReservationID = reservationId;

        //    var folioDetailresult = new ApiResult();
        //    var printresult = new ApiResult();
        //    var response = new PrintFolioStatementViewModel();
        //    try
        //    {
        //        var folioDetailurl = clsCommon.GetEnumDescription(Enums.FolioAPIRequest.GetFolioDetail);
        //        var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
        //        folioDetailresult = CommonService.CallWebAPIMethod(folioDetailurl, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
        //        if (folioDetailresult.Success)
        //        {
        //            ViewBag.folioDetail = JsonConvert.DeserializeObject<dynamic>(folioDetailresult.Data.ToString());

        //        }

        //        SearchFolioPrintStatement printModel = new SearchFolioPrintStatement();
        //        printModel.FolioID = folioId;
        //        printModel.ReservationID = reservationId;
        //        printModel.StartDate = startDate;
        //        printModel.EndDate = endDate;

        //        var printurl = clsCommon.GetEnumDescription(Enums.FolioAPIRequest.PrintFolioStatement);
        //        var printData = JsonConvert.SerializeObject(printModel, Formatting.Indented);
        //        printresult = CommonService.CallWebAPIMethod(printurl, printData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
        //        if (printresult.Success)
        //        {
        //            response = JsonConvert.DeserializeObject<PrintFolioStatementViewModel>(printresult.Data.ToString());
        //        }

        //        ViewBag.PropertyName = HttpContext.Session.getPropertyName();
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Message"] = ex.Message;
        //    }
        //    return View(response);
        //}
        public PartialViewResult ReservationHouseKeeping(string reservationId,String roomId, string folioName, string reservationno,string Roomno)
        {
           ViewBag.reservationId = reservationId;
            ViewBag.roomId = roomId;
            ViewBag.folioNamel = folioName;
            ViewBag.reservationno = reservationno;
            ViewBag.Roomno = Roomno;
            return PartialView("_ReservationHouseKeeping");
        }
    }
}