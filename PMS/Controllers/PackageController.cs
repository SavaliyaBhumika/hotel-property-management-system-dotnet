using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using DBconnection.Model.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using DBconnection.Model;
using Common.Helpers;
using Newtonsoft.Json;
using DBconnection.Services;
using PMS.Helper;
using DBconnection.Helpers;
using PMS.Areas.backoffice.Controllers;
using System.Security.Claims;

namespace PMS.Controllers
{
    public class PackageController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private AccountController _accountController;
        private ProjectTermController _projectTermController;

        public PackageController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, AccountController accountController, ProjectTermController projectTermController)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _accountController = accountController;
            _projectTermController = projectTermController;
        }

        public IActionResult PackageList()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetPackageList()
        {
            RateCardModel employeeViewModel = new RateCardModel();
            int recordsTotal = 0;
            SearchRateCardVM model = new SearchRateCardVM();
            //model.CompanyID = _httpContextAccessor.HttpContext.Session.GetString("companyid");
            //model.PropertyID = _httpContextAccessor.HttpContext.Session.getPropertyId();
            model.RateType_Term = "Package";
            model.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            model.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            model.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();

            var start = Request.Form["start"].FirstOrDefault();
            var draw = Request.Form["draw"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();
            int skip = start != null ? Convert.ToInt32(start) : 0;
            model.PageNum = ((int.Parse(start) / model.PageSize) + 1);

            var apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.RateCardAPIRequest.GetRateCardList);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var ratecardData = new List<RateCardModel>();
                if (apiresult.Success)
                {
                    ratecardData = JsonConvert.DeserializeObject<List<RateCardModel>>(apiresult.Data.ToString());
                    apiresult.Data = ratecardData;
                }
                else
                {
                    apiresult.Data = ratecardData;
                    TempData["Message"] = apiresult.Message;
                }
                if (ratecardData.Count() > 0)
                {
                    recordsTotal = ratecardData.Count();
                }

                return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = ratecardData });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IActionResult PackageCreate()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string propertyID = allCookie["Propertyid"];
            RateCardViewModel inputModel = new RateCardViewModel();

            try
            {
                #region RoomTypelist for RateCard
                SearchRoomTypeModel model = new SearchRoomTypeModel();
                model.CompanyID = companyID;
                model.PropertyID = propertyID;

                var roomtyperesult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.RoomTypeAPIRequest.GetRoomTypeList),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var roomtypeData = new List<RoomTypesModel>();
                if (roomtyperesult.Success)
                {
                    roomtypeData = JsonConvert.DeserializeObject<List<RoomTypesModel>>(roomtyperesult.Data.ToString());
                    inputModel.roomtypelist = roomtypeData;
                }
                else
                {
                    roomtyperesult.Data = roomtypeData;
                    TempData["Message"] = roomtyperesult.Message;
                }
                #endregion

                #region Itemlist for RateCard
                SearchItemVM itemmodel = new SearchItemVM();
                itemmodel.CompanyID = companyID;
                itemmodel.PropertyID = propertyID;
                itemmodel.PageSize = 50;
                itemmodel.SortColumn = "Item Name";
                itemmodel.SortDirection = "asc";
                itemmodel.PageNum = 1;

                var itemresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.ItemAPIRequest.GetItemList),
                    JsonConvert.SerializeObject(itemmodel, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var itemData = new List<ItemModel>();
                if (itemresult.Success)
                {
                    itemData = JsonConvert.DeserializeObject<List<ItemModel>>(itemresult.Data.ToString());
                    inputModel.itemlist = itemData;
                }
                else
                {
                    itemresult.Data = itemData;
                    TempData["Message"] = itemresult.Message;
                }
                #endregion

                var apiresultterm = _projectTermController.GetProjectTermByCategoryName(null).Data as List<ProjectTermResultVM>;
                inputModel.MapRatenameList = apiresultterm.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapRateName_Term)).ToList();
                inputModel.StayTypeList = apiresultterm.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.StayType_Term)).ToList();
                inputModel.accountList = _accountController.GetAccountName(companyID, "RENT COLLECTION").Data as List<AccountModel>; ;

                return View(inputModel);
            }
            catch (Exception)
            {
                return View(inputModel);
            }

            //RateCardViewModel response = new RateCardViewModel();
            //return View(response);
        }

        public IActionResult EditPackage(string companyID, string propertyID, string PackageID)
        {
            RateCardViewModel inputModel = new RateCardViewModel();

            try
            {
                #region Ratecard
                SearchRateCardVM model = new SearchRateCardVM();
                model.CompanyID = companyID;
                model.PropertyID = propertyID;
                model.RateID = PackageID;
                model.PageSize = 1;
                model.PageNum = 1;

                var ratecardResult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.RateCardAPIRequest.GetRateCardByID),
                    JsonConvert.SerializeObject(model, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var ratecardData = new RateCardModel();
                if (ratecardResult.Success)
                {
                    ratecardData = JsonConvert.DeserializeObject<RateCardModel>(ratecardResult.Data.ToString());
                    inputModel.ratecard = ratecardData;
                }
                else
                {
                    ratecardResult.Data = ratecardData;
                    TempData["Message"] = ratecardResult.Message;
                }
                #endregion

                #region RoomTypelist for RateCard
                SearchRoomTypeModel roomtypemodel = new SearchRoomTypeModel();
                roomtypemodel.CompanyID = companyID;
                roomtypemodel.PropertyID = propertyID;

                var roomtyperesult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.RoomTypeAPIRequest.GetRoomTypeList),
                    JsonConvert.SerializeObject(roomtypemodel, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var roomtypeData = new List<RoomTypesModel>();
                if (roomtyperesult.Success)
                {
                    roomtypeData = JsonConvert.DeserializeObject<List<RoomTypesModel>>(roomtyperesult.Data.ToString());
                    inputModel.roomtypelist = roomtypeData;
                }
                else
                {
                    roomtyperesult.Data = roomtypeData;
                    TempData["Message"] = roomtyperesult.Message;
                }
                #endregion

                #region Itemlist for RateCard
                SearchItemVM itemmodel = new SearchItemVM();
                itemmodel.CompanyID = companyID;
                itemmodel.PropertyID = propertyID;
                itemmodel.PageSize = 50;
                itemmodel.SortColumn = "Item Name";
                itemmodel.SortDirection = "asc";
                itemmodel.PageNum = 1;

                var itemresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.ItemAPIRequest.GetItemList),
                    JsonConvert.SerializeObject(itemmodel, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var itemData = new List<ItemModel>();
                if (itemresult.Success)
                {
                    itemData = JsonConvert.DeserializeObject<List<ItemModel>>(itemresult.Data.ToString());
                    inputModel.itemlist = itemData;
                }
                else
                {
                    itemresult.Data = itemData;
                    TempData["Message"] = itemresult.Message;
                }
                #endregion

                #region RateCardDetaillist for RateCard
                SearchRateCardDetailVM ratecarddetailmodel = new SearchRateCardDetailVM();
                ratecarddetailmodel.CompanyID = companyID;
                ratecarddetailmodel.PropertyID = propertyID;
                ratecarddetailmodel.RateID = PackageID;
                ratecarddetailmodel.PageSize = 100;
                ratecarddetailmodel.PageNum = 1;

                var ratecarddetailresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.RateCardDetailAPIRequest.GetRateCardDetailList),
                    JsonConvert.SerializeObject(ratecarddetailmodel, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var ratecarddetailData = new List<RateCardDetailModel>(); ;
                if (ratecarddetailresult.Success)
                {
                    ratecarddetailData = JsonConvert.DeserializeObject<List<RateCardDetailModel>>(ratecarddetailresult.Data.ToString());
                    inputModel.ratedetaillist = ratecarddetailData;
                }
                else
                {
                    ratecarddetailresult.Data = ratecarddetailData;
                    TempData["Message"] = ratecarddetailresult.Message;
                }
                #endregion

                #region RateServiceslist for ratecard
                SearchRateServiceVM rateservicemodel = new SearchRateServiceVM();
                rateservicemodel.CompanyID = companyID;
                rateservicemodel.PropertyID = propertyID;
                rateservicemodel.RateID = PackageID;
                rateservicemodel.PageSize = 100;
                rateservicemodel.PageNum = 1;

                var rateserviceresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.RateServiceAPIRequest.GetRateServiceList),
                    JsonConvert.SerializeObject(rateservicemodel, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var rateserviceData = new List<RateServicesModel>(); ;
                if (rateserviceresult.Success)
                {
                    rateserviceData = JsonConvert.DeserializeObject<List<RateServicesModel>>(rateserviceresult.Data.ToString());
                    inputModel.rateservicelist = rateserviceData;
                }
                else
                {
                    rateserviceresult.Data = rateserviceData;
                    TempData["Message"] = rateserviceresult.Message;
                }
                #endregion

                var apiresultterm = _projectTermController.GetProjectTermByCategoryName(null).Data as List<ProjectTermResultVM>;
                inputModel.MapRatenameList = apiresultterm.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapRateName_Term)).ToList();
                inputModel.StayTypeList = apiresultterm.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.StayType_Term)).ToList();
                inputModel.accountList = _accountController.GetAccountName(companyID, "RENT COLLECTION").Data as List<AccountModel>; ;

                return View(inputModel);
            }
            catch (Exception)
            {
                return View(inputModel);
            }
        }
    }
}