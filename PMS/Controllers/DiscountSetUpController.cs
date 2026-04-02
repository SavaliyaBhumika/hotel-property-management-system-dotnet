using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class DiscountSetUpController : BaseController
    {
        private ProjectTermController _projectTermController;

        public DiscountSetUpController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;
        }
        public IActionResult DiscountSetUpList()
        {
            return View();
        }

        [HttpPost]
        public PartialViewResult AddDiscount(String companyId, String propertyId,string discountID, bool isNew)
        {
            DiscountsViewModel model = new DiscountsViewModel();
            SearchDiscountVM input = new SearchDiscountVM();
            var response = new DiscountsViewModel();
            var Discountbymodel = new DiscountsModel();
            model.DiscountID = discountID;
            model.CompanyID = companyId;
            model.PropertyID = propertyId;
           

            var DiscountMapping = _projectTermController.GetProjectTermByCategoryName( clsCommon.GetEnumDescription(Enums.TermCategory.DiscountMapping)).Data as List<ProjectTermResultVM>;
            response.DiscountMapping = DiscountMapping;

            var Discount_Type_Term = _projectTermController.GetProjectTermByCategoryName( clsCommon.GetEnumDescription(Enums.TermCategory.Discount_Type_Term)).Data as List<ProjectTermResultVM>;
            response.Discount_Type_Term = Discount_Type_Term;

            var DiscountTransType = _projectTermController.GetProjectTermByCategoryName(  clsCommon.GetEnumDescription(Enums.TermCategory.DiscountTransType_Term)).Data as List<ProjectTermResultVM>;
            response.DiscountTransType = DiscountTransType;

            ViewBag.ListMonth = Constants.MonthList;

            if (!isNew)
            {
                input.DiscountID = discountID;
                input.CompanyID = companyId;
                input.PropertyID = propertyId;
                input.PageNum = 1;
                input.PageSize = 50;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.DiscountAPIRequest.GetDiscountByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<DiscountsViewModel>(apiresult.Data.ToString());
                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    response.DiscountMapping = DiscountMapping;
                    response.Discount_Type_Term = Discount_Type_Term;
                    response.DiscountTransType = DiscountTransType;

                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            
        }
            return PartialView("_AddDiscount", response);
        }

        public ApiResult GetDiscountListDDL(string MapDiscountName_Term, string token = null)
        {
            SearchDiscountVM input = new SearchDiscountVM();
            input.MapDiscountName_Term = MapDiscountName_Term;
            input.PageNum = 1;
            input.PageSize = 1500;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.DiscountAPIRequest.GetDiscountListDDL);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                var response = new List<DiscountsModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<DiscountsModel>>(apiresult.Data.ToString());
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