using System;
using System.Collections.Generic;
using System.IO;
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
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class RoomController : BaseController
    {
        private ProjectTermController _projectTermController;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private IOptions<AppSettingsModel> _appSetting;
        public RoomController(IHttpContextAccessor httpContextAccessor,ProjectTermController projectTermController, IHostingEnvironment hostingEnvironment, IOptions<AppSettingsModel> appSetting)
        {
            _httpContextAccessor = httpContextAccessor;
            _projectTermController = projectTermController;
            _hostingEnvironment = hostingEnvironment;
            _appSetting = appSetting;
        }
        public IActionResult RoomList()
        {
            return View();
        }
        public IActionResult RoomCreate()
        {
            RoomViewModel response = new RoomViewModel();
            try
            {
                var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
                string companyID = allCookie["CompanyID"];
                string propertyID = allCookie["Propertyid"];

                var apiresult = new ApiResult();
                var roomTypeModel = new SearchRoomVM();
                roomTypeModel.CompanyID = companyID;
                roomTypeModel.PropertyID = propertyID;

                var url = clsCommon.GetEnumDescription(Enums.RoomAPIRequest.GetRoomCreateAllList);
                var jsonData = JsonConvert.SerializeObject(roomTypeModel, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                response = JsonConvert.DeserializeObject<RoomViewModel>(apiresult.Data.ToString());


                return View(response);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                return View(response);
            }


        }

        public IActionResult RoomEdit(string roomId)
        {
            RoomViewModel response = new RoomViewModel();
            try
            {
                var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
                string companyID = allCookie["CompanyID"];
                string propertyID = allCookie["Propertyid"];
                string[] minimalHKP = null;
                string[] fullHKP = null;
                var documentAPIResult = new ApiResult();
                var listDocument = new List<DocumentResultVM>();


                var apiresult = new ApiResult();
                var roomTypeModel = new SearchRoomVM();
                roomTypeModel.CompanyID = companyID;
                roomTypeModel.PropertyID = propertyID;
                roomTypeModel.RoomID = roomId;

                var searchDocument = new SearchDocumentVM();
                searchDocument.CompanyID = companyID;
                searchDocument.PropertyID = propertyID;
                searchDocument.AssociationID = roomId;
                searchDocument.PageNum = 1;
                searchDocument.PageSize = 100;

                var documentUrl = clsCommon.GetEnumDescription(Enums.DocumentAPIRequest.GetDocumentByID);
                var documentData = JsonConvert.SerializeObject(searchDocument, Formatting.Indented);
                documentAPIResult = CommonService.CallWebAPIMethod(documentUrl, documentData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                listDocument = JsonConvert.DeserializeObject<List<DocumentResultVM>>(documentAPIResult.Data.ToString());

                var url = clsCommon.GetEnumDescription(Enums.RoomAPIRequest.GetRoomCreateAllList);
                var jsonData = JsonConvert.SerializeObject(roomTypeModel, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                response = JsonConvert.DeserializeObject<RoomViewModel>(apiresult.Data.ToString());
                response.RoomModel.jsonOldData = JsonConvert.SerializeObject(response.RoomModel);
                //string imagePath = Path.Combine("Upload", response.RoomModel.CompanyID, "Property", response.RoomModel.PropertyID, "Room", response.RoomModel.RoomID, "thumb");
                //string originalPath = Path.Combine("Upload",response.RoomModel.CompanyID, "Property", response.RoomModel.PropertyID, "Room", response.RoomModel.RoomID);
                //for (var i = 0; i < listDocument.Count; i++)
                //{
                //    listDocument[i].DocumentPath = Path.Combine(_appSetting.Value.APIURL, imagePath, listDocument[i].FileName);
                //    listDocument[i].OriginalDocumentPath = Path.Combine(_appSetting.Value.APIURL, originalPath, listDocument[i].FileName);
                //}

                response.documentList = listDocument;
                minimalHKP = (response.RoomModel.MinimalHKPDays_Term == null ? new string[7] : response.RoomModel.MinimalHKPDays_Term.Split(","));
                fullHKP = (response.RoomModel.FullHKPDays_Term == null ? new string[7] : response.RoomModel.FullHKPDays_Term.Split(","));
                ViewBag.miniHKP = minimalHKP;
                ViewBag.fullHKP = fullHKP;

                return View(response);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                return View(response);
            }
        }
        public PartialViewResult AddBed(string roomId)
        {
            List<RoomsModel> response = new List<RoomsModel>();
            var apiresult = new ApiResult();
            try
            {

                var url = clsCommon.GetEnumDescription(Enums.RoomAPIRequest.GetBedList);
                String bedListurl = string.Format(url, roomId);
                apiresult = CommonService.CallWebAPIMethod(bedListurl, null, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                response = JsonConvert.DeserializeObject<List<RoomsModel>>(apiresult.Data.ToString());

                return PartialView("_AddBed", response);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                return PartialView("_AddBed", response);
            }
        }

        public PartialViewResult CopyRoom()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string propertyID = allCookie["Propertyid"];
            List<RoomsModel> response = new List<RoomsModel>();
            var model = new SearchRoomVM();
            CopyRoomModel roomCopy = new CopyRoomModel();
            var apiresult = new ApiResult();
            try
            {
                model.CompanyID = companyID;
                model.PropertyID = propertyID;
                model.PageNum = 1;
                model.PageSize = 100;

                var url = clsCommon.GetEnumDescription(Enums.RoomAPIRequest.GetRoomList);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                response = JsonConvert.DeserializeObject<List<RoomsModel>>(apiresult.Data.ToString());
                roomCopy.RoomModel = response;
                return PartialView("_CopyRoom", roomCopy);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                return PartialView("_CopyRoom", roomCopy);
            }
        }

        public ApiResult GetAllVacantRoom(SearchGetAllVacantRoomVM input, string token = null)
        {
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.RoomAPIRequest.GetAllVacantRoom);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                var response = new List<RoomsModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<RoomsModel>>(apiresult.Data.ToString());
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
    }
}