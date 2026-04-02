using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;
using static Common.Helpers.Enums;

namespace PMS.Controllers
{
    public class CategoryController : BaseController
    {
        private ProjectTermController _projectTermController;
        public CategoryController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;
        }
        public IActionResult CategoryList()
        {
            return View();
        }

        public PartialViewResult CategoryCreate(String companyId, String propertyid, String categoryId, bool isNew)
        {
            //   var model = new EmailtemplateModel();

            SearchCategoryVM model = new SearchCategoryVM();
            SearchCategoryVM categoryModel = new SearchCategoryVM();
            SearchTransactionpointVM transactionModel = new SearchTransactionpointVM();
            List<CategoryModel> listcategory = new List<CategoryModel>();
            List<TransactionPointsModel> listLoation = new List<TransactionPointsModel>();
            var response = new CategoryViewModel();
            var apiresult1 = new ApiResult();
            var apiresult2 = new ApiResult();

            categoryModel.CompanyID = companyId;
            categoryModel.PropertyID = propertyid;
            categoryModel.PageNum = 1;
            categoryModel.PageSize = 100;

            transactionModel.CompanyID = companyId;
            transactionModel.PropertyID = propertyid;
            transactionModel.PageNum = 1;
            transactionModel.PageSize = 100;

            var url1 = clsCommon.GetEnumDescription(Enums.CategoryAPIRequest.GetCategoryList);
            var jsonData1 = JsonConvert.SerializeObject(categoryModel, Formatting.Indented);
            apiresult1 = CommonService.CallWebAPIMethod(url1, jsonData1, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            listcategory = JsonConvert.DeserializeObject<List<CategoryModel>>(apiresult1.Data.ToString());
            response.parentCategory = listcategory;

            var url2 = clsCommon.GetEnumDescription(Enums.TransactionAPIRequest.GetTransactionList);
            var jsonData2 = JsonConvert.SerializeObject(transactionModel, Formatting.Indented);
            apiresult2 = CommonService.CallWebAPIMethod(url2, jsonData2, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            listLoation = JsonConvert.DeserializeObject<List<TransactionPointsModel>>(apiresult2.Data.ToString());
            response.Location = listLoation;

            var mapCategoryName = _projectTermController.GetProjectTermByCategoryName(  clsCommon.GetEnumDescription(Enums.TermCategory.CategoryType)).Data as List<ProjectTermResultVM>;
            response.MapCategoryName = mapCategoryName;

            string statusTerm = clsCommon.GetEnumDescription(StatusTerm.Active);
            response.Status_Term = statusTerm;

            if (!isNew)
            {
                model.CompanyID = companyId;
                model.PropertyID = propertyid;
                model.CategoryID = categoryId;
                model.PageNum = 1;
                model.PageSize = 500;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.CategoryAPIRequest.GetCategoryByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<CategoryViewModel>(apiresult.Data.ToString());
                    for (var i = 0; i < listLoation.Count; i++)
                    {
                        bool IsFind = response.locationCategory.Where(c => c.TransactionPointID == listLoation[i].TransactionPointID).Any();
                        listLoation[i].IsCheckedLocation = IsFind;
                    }
                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    response.MapCategoryName = mapCategoryName;
                    response.parentCategory = listcategory;
                    response.Location = listLoation;
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }

            return PartialView("_CategoryCreate", response);
        }

        public ApiResult GetCategory(string companyID, string propertyID)
        {
            SearchCategoryVM input = new SearchCategoryVM();
            input.CompanyID = companyID;
            input.PropertyID = propertyID;
            input.PageNum = 1;
            input.PageSize = 150;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.CategoryAPIRequest.GetCategoryList);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var response = new   List<CategoryModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<CategoryModel>>(apiresult.Data.ToString());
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