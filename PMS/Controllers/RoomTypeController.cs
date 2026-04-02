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
    public class RoomTypeController : BaseController
    {
        private ProjectTermController _projectTermController;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private IOptions<AppSettingsModel> _appSetting;
        public RoomTypeController(IHttpContextAccessor httpContextAccessor,ProjectTermController projectTermController, IHostingEnvironment hostingEnvironment, IOptions<AppSettingsModel> appSetting)
        {
            _httpContextAccessor = httpContextAccessor;
            _projectTermController = projectTermController;
            _hostingEnvironment = hostingEnvironment;
            _appSetting = appSetting;
        }
        public IActionResult RoomTypeList()
        {
            return View();
        }
        public IActionResult RoomTypeCreate()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string propertyID = allCookie["Propertyid"];

            RoomTypeViewModel response = new RoomTypeViewModel();
            var apiresult = _projectTermController.GetProjectTermByCategoryName(null).Data as List<ProjectTermResultVM>;
            response.bedType = apiresult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.BedType)).ToList();
            response.MapRoomtypeName = apiresult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapRoomTypes)).ToList();

            var apiresult1 = new ApiResult();
            var depositmodel = new SearchDepositVM();
            depositmodel.CompanyID = companyID;
            depositmodel.PropertyID = propertyID;
            depositmodel.PageNum = 1;
            depositmodel.PageSize = 100;

            var url = clsCommon.GetEnumDescription(Enums.DepositAPIRequest.GetDepositList);
            var jsonData = JsonConvert.SerializeObject(depositmodel, Formatting.Indented);
            apiresult1 = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult1.Success)
            {
                response.Deposit = JsonConvert.DeserializeObject<List<DepositModel>>(apiresult1.Data.ToString());
                apiresult1.Data = response;
            }
            else
            {
                apiresult1.Data = response;
                TempData["Message"] = apiresult1.Message;
            }

            ViewBag.defaultPath = Constants.defaultImage;
            return View(response);
        }
        public PartialViewResult RoomTypeImageList()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];

            //RoomTypeViewModel response = new RoomTypeViewModel();
            //var apiresult = _projectTermController.GetProjectTermByCategoryName(companyID, null).Data as List<ProjectTermResultVM>;
            //response.bedType = apiresult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.BedType)).ToList();
            //response.MapRoomtypeName = apiresult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapRoomTypes)).ToList();

            return PartialView("_RoomTypeImageList");
        }

        public IActionResult RoomTypeEdit(string roomTypeId, string propertyId)
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            var apiresult = new ApiResult();
            var apiresult1 = new ApiResult();
            var documentAPIResult = new ApiResult();
            var listDeposit = new List<DepositModel>();
            var listDocument = new List<DocumentResultVM>();
            RoomTypeViewModel response = new RoomTypeViewModel();

            var projectTerm = _projectTermController.GetProjectTermByCategoryName(null).Data as List<ProjectTermResultVM>;
            ViewBag.defaultPath = Constants.defaultImage;

            var model = new SearchRoomTypeModel();
            model.CompanyID = companyID;
            model.PropertyID = propertyId;
            model.RoomTypeID = roomTypeId;


            var url = clsCommon.GetEnumDescription(Enums.RoomTypeAPIRequest.GetRoomTypeByID);
            var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            var depositmodel = new SearchDepositVM();
            depositmodel.CompanyID = companyID;
            depositmodel.PropertyID = propertyId;
            depositmodel.PageNum = 1;
            depositmodel.PageSize = 100;

            var url1 = clsCommon.GetEnumDescription(Enums.DepositAPIRequest.GetDepositList);
            var jsonData1 = JsonConvert.SerializeObject(depositmodel, Formatting.Indented);
            apiresult1 = CommonService.CallWebAPIMethod(url1, jsonData1, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            listDeposit = JsonConvert.DeserializeObject<List<DepositModel>>(apiresult1.Data.ToString());

            var searchDocument = new SearchDocumentVM();
            searchDocument.CompanyID = companyID;
            searchDocument.PropertyID = propertyId;
            searchDocument.AssociationID = roomTypeId;
            searchDocument.PageNum = 1;
            searchDocument.PageSize = 100;

            var documentUrl = clsCommon.GetEnumDescription(Enums.DocumentAPIRequest.GetDocumentByID);
            var documentData = JsonConvert.SerializeObject(searchDocument, Formatting.Indented);
            documentAPIResult = CommonService.CallWebAPIMethod(documentUrl, documentData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
            listDocument = JsonConvert.DeserializeObject<List<DocumentResultVM>>(documentAPIResult.Data.ToString());


            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<RoomTypeViewModel>(apiresult.Data.ToString());

                response.jsonOldData = JsonConvert.SerializeObject(response);
                for (var i = 0; i < listDeposit.Count; i++)
                {
                    bool IsFind = response.DepositList.Where(c => c.DepositID == listDeposit[i].DepositID).Any();
                    listDeposit[i].IsDepositChecked = IsFind;
                    if(IsFind == true)
                    {
                        listDeposit[i].DepositAmount = response.DepositList.Where(c => c.DepositID == listDeposit[i].DepositID).Select(c => c.DepositAmt).FirstOrDefault();
                    }
                   
                }

                response.Deposit = listDeposit;
                response.bedType = projectTerm.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.BedType)).ToList();
                response.MapRoomtypeName = projectTerm.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapRoomTypes)).ToList();
                //if (response.RoomTypeID != null && !string.IsNullOrEmpty(response.Thumbnail))
                //{
                //    string webRootPath = _hostingEnvironment.WebRootPath; //_hostingEnvironment.WebRootPath; // root path with /wwwroot
                //    response.Thumbnail = Path.Combine(_appSetting.Value.APIURL, "Upload", response.CompanyID, "RoomType", response.RoomTypeID, "thumb", response.Thumbnail);

                //}
                if (string.IsNullOrEmpty(response.Thumbnail))
                {
                    response.ThumbnailImagePath = _appSetting.Value.DefaultPropertyImagePath;
                }
                //string imagePath = Path.Combine("Upload", response.CompanyID, "Property", response.PropertyID, "RoomType", response.RoomTypeID, "thumb");
                //string originalPath = Path.Combine("Upload", response.CompanyID, "Property", response.PropertyID, "RoomType", response.RoomTypeID);
                //for (var i = 0; i < listDocument.Count; i++)
                //{
                //    listDocument[i].DocumentPath = Path.Combine(_appSetting.Value.APIURL, imagePath, listDocument[i].FileName);
                //    listDocument[i].OriginalDocumentPath = Path.Combine(_appSetting.Value.APIURL, originalPath, listDocument[i].FileName);
                //}

                response.documentList = listDocument;

                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return View(response);
        }

        public ApiResult GetRoomTypeListDDL(string token = null)
        {
            SearchRoomTypeModel input = new SearchRoomTypeModel();
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.RoomTypeAPIRequest.GetRoomTypeListDDL);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                var response = new List<RoomTypesModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<RoomTypesModel>>(apiresult.Data.ToString());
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