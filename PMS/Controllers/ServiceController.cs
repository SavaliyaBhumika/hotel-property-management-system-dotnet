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
using PMS.Areas.backoffice.Controllers;
using PMS.Helper;

namespace PMS.Controllers
{
    public class ServiceController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private AccountController _accountController;
        private ProjectTermController _projectTermController;

        public ServiceController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, AccountController accountController, ProjectTermController projectTermController)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _accountController = accountController;
            _projectTermController = projectTermController;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ServicePackageCreate()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string propertyID = allCookie["Propertyid"];
            RateCardViewModel inputModel = new RateCardViewModel();

            try
            {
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

                var apiresultterm = _projectTermController.GetProjectTermByCategoryName( null).Data as List<ProjectTermResultVM>;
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

        public IActionResult ServicePackageEdit(string companyID, string propertyID, string RatecardID)
        {
            RateCardViewModel inputModel = new RateCardViewModel();

            try
            {
                #region Ratecard
                SearchRateCardVM model = new SearchRateCardVM();
                model.CompanyID = companyID;
                model.PropertyID = propertyID;
                model.RateID = RatecardID;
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

                #region RateServiceslist for ratecard
                SearchRateServiceVM rateservicemodel = new SearchRateServiceVM();
                rateservicemodel.CompanyID = companyID;
                rateservicemodel.PropertyID = propertyID;
                rateservicemodel.RateID = RatecardID;
                rateservicemodel.PageSize = 100;
                rateservicemodel.PageNum = 1;

                var rateserviceresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.RateServiceAPIRequest.GetRateServiceList),
                    JsonConvert.SerializeObject(rateservicemodel, Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var rateserviceData = new List<RateServicesModel>();
                if (rateserviceresult.Success)
                {
                    rateserviceData = JsonConvert.DeserializeObject<List<RateServicesModel>>(rateserviceresult.Data.ToString());
                    inputModel.rateservicelist = rateserviceData;
                    if (inputModel.rateservicelist.Count > 0)
                    {
                        inputModel.rateservicelist[0].totalAmount = inputModel.rateservicelist.Sum(c => c.TotalAmt);
                    }
                    inputModel.ratecard.jsonOldData = JsonConvert.SerializeObject(inputModel);
                }
                else
                {
                    rateserviceresult.Data = rateserviceData;
                    TempData["Message"] = rateserviceresult.Message;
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

              

                var apiresultterm = _projectTermController.GetProjectTermByCategoryName( null).Data as List<ProjectTermResultVM>;
                inputModel.MapRatenameList = apiresultterm.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapRateName_Term)).ToList();
                inputModel.StayTypeList = apiresultterm.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.StayType_Term)).ToList();
                inputModel.accountList = _accountController.GetAccountName(companyID, "RENT COLLECTION").Data as List<AccountModel>;

                return View(inputModel);
            }
            catch (Exception)
            {
                return View(inputModel);
            }
        }
    }
}