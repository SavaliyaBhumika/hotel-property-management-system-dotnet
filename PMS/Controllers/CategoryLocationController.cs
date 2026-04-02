using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PMS.Controllers
{
    public class CategoryLocationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        public ApiResult GetCategoryLocation(string companyID, string propertyID, string categoryID)
        {
            SearchCategoryLocationVM input = new SearchCategoryLocationVM();
            input.CompanyID = companyID;
            input.PropertyID = propertyID;
            input.CategoryID = categoryID;
            input.PageNum = 1;
            input.PageSize = 150;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.CategoryLocationAPIRequest.GetCategoryLocationList);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var response = new List<CategoryLocationModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<CategoryLocationModel>>(apiresult.Data.ToString());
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