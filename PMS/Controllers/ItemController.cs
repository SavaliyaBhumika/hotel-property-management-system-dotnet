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
using PMS.Areas.backoffice.Controllers;
using PMS.Helper;

namespace PMS.Controllers
{
    public class ItemController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private ProjectTermController _projectTermController;
        private AccountController _accountController;
        private CategoryController _categoryController;
        private CategoryLocationController _categoryLocationController;
        private ItemCategoryController _itemCategoryController;
        private ItemTaxJoinController _itemTaxJoinController;
        private IOptions<AppSettingsModel> _appSetting;

        public ItemController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, ProjectTermController projectTermController, AccountController accountController, CategoryController categoryController, CategoryLocationController categoryLocationController, ItemCategoryController itemCategoryController, ItemTaxJoinController itemTaxJoinController, IOptions<AppSettingsModel> appSetting)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _projectTermController = projectTermController;
            _accountController = accountController;
            _categoryController = categoryController;
            _categoryLocationController = categoryLocationController;
            _itemCategoryController = itemCategoryController;
            _itemTaxJoinController = itemTaxJoinController;
            _appSetting = appSetting;
        }

        public IActionResult Index()
        {
            return View();
        }
        public PartialViewResult GetPropertyList(SearchItemVM input)
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;

            if (string.IsNullOrEmpty(input.CompanyID))
            {
                input.CompanyID = allCookie["CompanyID"];
            }
            if (string.IsNullOrEmpty(input.PropertyID))
            {
                input.PropertyID = allCookie["Propertyid"];
            }

            var apiresult = new ApiResult();
            var response = new List<ItemModel>();
            try
            {
                apiresult = GetItemList(input);
                if (apiresult.Success)
                {
                    response = apiresult.Data as List<ItemModel>;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message; 
                    return PartialView("_partialUnauthorized");
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
            }
            return PartialView("_GetItemList", response);
        }

        public IActionResult AddItem()
        {
            return View();
        }

        public PartialViewResult AddNewItem(DefaultCompanyModel defaultInput)
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string createdBY = string.IsNullOrEmpty(defaultInput.UserID) ? allCookie["UserId"] : defaultInput.UserID;
            string propertyID = string.IsNullOrEmpty(defaultInput.PropertyID) ? allCookie["Propertyid"] : defaultInput.PropertyID;

            var input = new ItemViewModel();
            input.itemModel.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
            input.itemModel.CompanyID = companyID;
            input.itemModel.CreatedBy = createdBY;
            input.itemModel.PropertyID = propertyID;
            input.itemModel.Thumbnail = _appSetting.Value.DefaultPropertyImagePath;

            #region bind Dropdownlist 
            var postingAccountApiResult = _accountController.GetAccountName(companyID, clsCommon.GetEnumDescription(Enums.AccountPurposeTerm.RoomServiceCharge));
            if (postingAccountApiResult.Success && postingAccountApiResult.Data != null)
            {
                input.postingAccountList = postingAccountApiResult.Data as List<AccountModel>;
            }
            var categoryApiResult = _categoryController.GetCategory(companyID, propertyID);
            if (categoryApiResult.Success && categoryApiResult.Data != null)
            {
                input.categoryList = categoryApiResult.Data as List<CategoryModel>;
            }

            #endregion

            #region tax join 
            var accountApiResult = _accountController.GetAccountName(companyID, clsCommon.GetEnumDescription(Enums.AccountPurposeTerm.TAX));
            if (accountApiResult.Success && accountApiResult.Data != null)
            {
                var taxAccountList = accountApiResult.Data as List<AccountModel>;

                if (taxAccountList != null)
                {
                    foreach (var item in taxAccountList)
                    {
                        ItemTaxJoinModel model = new ItemTaxJoinModel();
                        model.CompanyID = companyID;
                        model.DisplayName = item.DisplayName;
                        model.TAXRate = Convert.ToDecimal(item.TAXRate);
                        model.PropertyID = propertyID;
                        model.TaxAcctID = item.AcctID;
                        model.AssignBy = createdBY;
                        model.IsTaxFlat = item.IsTAXFlat.Value;
                        input.taxAccountList.Add(model);
                    }
                }
            }
            #endregion

            #region bind Dropdownlist 

            string UOM = clsCommon.GetEnumDescription(Enums.TermCategory.UOM);
            string MapItemName = clsCommon.GetEnumDescription(Enums.TermCategory.MapItemName);
            string ItemType = clsCommon.GetEnumDescription(Enums.TermCategory.ItemType);

            string concatProjectTerm = string.Concat(UOM, MapItemName, ItemType);

            var projectTermApiResult = _projectTermController.GetProjectTermByCategoryName(concatProjectTerm);
            if (projectTermApiResult.Success && projectTermApiResult.Data != null)
            {
                var projectTermList = projectTermApiResult.Data as List<ProjectTermResultVM>;
                input.unitOfMessureList = projectTermList.Where(c => c.CategoryName == UOM).ToList();
                input.mappingList = projectTermList.Where(c => c.CategoryName == MapItemName).ToList();
                input.itemTypeTermList = projectTermList.Where(c => c.CategoryName == ItemType).ToList();
            }
            #endregion

            ViewBag.defaultPath = Constants.defaultImage;

            return PartialView("_AddNewItem", input);
        }

        public IActionResult EditItem(string companyID, string propertyID, string itemID, string data)
        {
            var input = new ItemViewModel();
            var apiResult = new ApiResult();
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string createdBY = allCookie["UserId"];


            var searchInput = new SearchItemVM();
            searchInput.ItemID = itemID;
            searchInput.CompanyID = companyID;
            searchInput.PropertyID = propertyID;
            searchInput.PageNum = 1;
            searchInput.PageSize = 1;


            var url = clsCommon.GetEnumDescription(Enums.ItemAPIRequest.GetItemByID);
            var jsonData = JsonConvert.SerializeObject(searchInput, Formatting.Indented);
            apiResult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));


            if (apiResult.Success)
            {
                input.itemModel = JsonConvert.DeserializeObject<ItemModel>(apiResult.Data.ToString());
                input.itemModel.jsonOldData = JsonConvert.SerializeObject(input.itemModel);

                if (string.IsNullOrEmpty(input.itemModel.Thumbnail))
                {
                    input.itemModel.ThumbnailImagePath = _appSetting.Value.DefaultPropertyImagePath;
                }
            }

            #region bind Dropdownlist 
            var postingAccountApiResult = _accountController.GetAccountName(companyID, clsCommon.GetEnumDescription(Enums.AccountPurposeTerm.RoomServiceCharge));
            if (postingAccountApiResult.Success && postingAccountApiResult.Data != null)
            {
                input.postingAccountList = postingAccountApiResult.Data as List<AccountModel>;
            }

            var categoryApiResult = _categoryController.GetCategory(companyID, propertyID);
            if (categoryApiResult.Success && categoryApiResult.Data != null)
            {
                input.categoryList = categoryApiResult.Data as List<CategoryModel>;
            }
            #endregion

            #region bind Dropdownlist 

            string UOM = clsCommon.GetEnumDescription(Enums.TermCategory.UOM);
            string MapItemName = clsCommon.GetEnumDescription(Enums.TermCategory.MapItemName);
            string ItemType = clsCommon.GetEnumDescription(Enums.TermCategory.ItemType);

            string concatProjectTerm = string.Concat(UOM, MapItemName, ItemType);

            var projectTermApiResult = _projectTermController.GetProjectTermByCategoryName(concatProjectTerm, data);

            if (projectTermApiResult.Success && projectTermApiResult.Data != null)
            {
                var projectTermList = projectTermApiResult.Data as List<ProjectTermResultVM>;
                input.unitOfMessureList = projectTermList.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.UOM)).ToList();
                input.mappingList = projectTermList.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapItemName)).ToList();
                input.itemTypeTermList = projectTermList.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.ItemType)).ToList();
            }
            #endregion

            #region item tax join
            var itemTaxJoinApiResult = _itemTaxJoinController.GetItemTaxJoin(companyID, propertyID, input.itemModel.ItemID) as ApiResult;

            var getItemTaxJoinData = itemTaxJoinApiResult.Data as List<ItemTaxJoinModel>;

            if (itemTaxJoinApiResult.Success && itemTaxJoinApiResult.Data != null)
            {
                if (getItemTaxJoinData.Count > 0)
                {
                    input.taxAccountList = itemTaxJoinApiResult.Data;
                }
            }

            var accountApiResult = _accountController.GetAccountName(companyID, clsCommon.GetEnumDescription(Enums.AccountPurposeTerm.TAX));
            if (accountApiResult.Success && accountApiResult.Data != null)
            {
                var taxAccountList = accountApiResult.Data as List<AccountModel>;

                if (taxAccountList != null)
                {
                    foreach (var item in taxAccountList)
                    {
                        if (!input.taxAccountList.Any(c => c.DisplayName == item.DisplayName && c.TaxAcctID == item.AcctID))
                        {
                            ItemTaxJoinModel model = new ItemTaxJoinModel();
                            model.CompanyID = companyID;
                            model.DisplayName = item.DisplayName;
                            model.TAXRate = Convert.ToDecimal(item.TAXRate);
                            model.PropertyID = propertyID;
                            model.TaxAcctID = item.AcctID;
                            model.AssignBy = createdBY;
                            model.IsTaxFlat = item.IsTAXFlat.Value;
                            input.taxAccountList.Add(model);
                        }
                    }
                }
            }
            #endregion 
            return View(input);
        }

        [HttpPost]
        public PartialViewResult AddCategoryItems(ItemCategory input)
        {
            if (!string.IsNullOrEmpty(input.CompanyID) && !string.IsNullOrEmpty(input.PropertyID) && !string.IsNullOrEmpty(input.ItemID))
            {
                #region bind ItemCategory 
                var itemCategoryApiResult = _itemCategoryController.GetItemCategoryByItemID(input.CompanyID, input.PropertyID, input.ItemID);
                if (itemCategoryApiResult.Success && itemCategoryApiResult.Data != null)
                {
                    input.itemCategoryList = itemCategoryApiResult.Data as List<ItemCategoryModel>;
                }
                #endregion
            }

            ItemCategory item = new ItemCategory();
            if (input.IterationIdForDelete != null)
            {

                if (!string.IsNullOrEmpty(input.itemCategoryList[input.IterationIdForDelete.Value].ItemCategoryID))
                {
                    input.itemCategoryList[input.IterationIdForDelete.Value].IsTempDelete = true;
                }
                else
                {
                    input.itemCategoryList.RemoveAt(Convert.ToInt32(input.IterationIdForDelete.Value));
                }

            }
            else
            {
                // new add or update item
                if (!string.IsNullOrEmpty(input.itemCategory.CategoryID) && !string.IsNullOrEmpty(input.itemCategory.TransactionPointID))
                {

                    var insertedItemObject = input.itemCategoryList.FirstOrDefault(c => c.CategoryID == input.itemCategory.CategoryID && c.TransactionPointID == input.itemCategory.TransactionPointID && !string.IsNullOrEmpty(c.ItemCategoryID) && c.IsTempDelete != false);
                    if (insertedItemObject != null)
                    {
                        insertedItemObject.IsTempDelete = false;
                    }
                    else
                    {
                        if (!input.itemCategoryList.Any(c => c.CategoryID == input.itemCategory.CategoryID && c.TransactionPointID == input.itemCategory.TransactionPointID))
                        {
                            ItemCategoryModel model = new ItemCategoryModel();
                            model.CategoryID = input.itemCategory.CategoryID;
                            model.CategoryName = input.itemCategory.CategoryName;
                            //  model.Category_Location_Term = input.itemCategory.Category_Location_Term;
                            model.CompanyID = input.itemCategory.CompanyID;
                            model.IsActive = input.itemCategory.IsActive;
                            model.IsSynch = input.itemCategory.IsSynch;
                            model.IsTempDelete = input.itemCategory.IsTempDelete;
                            model.ItemCategoryID = input.itemCategory.ItemCategoryID;
                            model.ItemID = input.itemCategory.ItemID;
                            model.Location_Term = input.itemCategory.Location_Term;
                            model.PropertyID = input.itemCategory.PropertyID;
                            model.SeqNo = input.itemCategory.SeqNo;
                            model.SynchOn = input.itemCategory.SynchOn;
                            model.TransactionPointID = input.itemCategory.TransactionPointID;
                            input.itemCategoryList.Add(model);
                        }
                        else
                        {
                            input.ErrorMessage = "This Category With Location Item Is already exist.";
                        }
                    }
                }

            }
            return PartialView("_AddCategoryItems", input);
        }

        public ApiResult GetItemList(SearchItemVM input)
        {
            SearchItemVM model = new SearchItemVM();
            model.CompanyID = input.CompanyID;
            model.PropertyID = input.PropertyID;
            model.PageNum = 1;
            model.PageSize = 100;
            var itemList = new List<ItemModel>();
            var apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.ItemAPIRequest.GetItemList);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), input.Token);
                if (apiresult.Success)
                {
                    apiresult.Data = JsonConvert.DeserializeObject<List<ItemModel>>(apiresult.Data.ToString());

                }
                return apiresult;
            }
            catch (Exception ex)
            {
                apiresult.Success = false;
                apiresult.Message = ex.Message;
                apiresult.Data = new List<ItemModel>();
                return apiresult;
            }
        }

        public ApiResult GetCategoryLocation(string companyID, string propertyID, string categoryID)
        {
            ApiResult apiResult = new ApiResult();

            List<CategoryLocationModel> lst = new List<CategoryLocationModel>();
            var categoryLocationApiResult = _categoryLocationController.GetCategoryLocation(companyID, propertyID, categoryID);
            if (categoryLocationApiResult.Success && categoryLocationApiResult.Data != null)
            {
                apiResult.Success = true;
                apiResult.Data = categoryLocationApiResult.Data as List<CategoryLocationModel>;
            }
            else
            {
                apiResult.Success = false;
                apiResult.Data = lst;
                apiResult.Message = categoryLocationApiResult.Message;
            }

            return apiResult;
        }
    }
}