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

namespace PMS.Controllers
{
    public class ItemCategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public ApiResult GetItemCategoryByItemID(string companyID, string propertyID, string itemID)
        {
            SearchItemCategoryVM input = new SearchItemCategoryVM();
            input.CompanyID = companyID;
            input.PropertyID = propertyID;
            input.ItemID = itemID;
            input.PageNum = 1;
            input.PageSize = 150;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.ItemCategoryAPIRrquest.GetItemCategoryList);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var response = new List<ItemCategoryModel>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<ItemCategoryModel>>(apiresult.Data.ToString());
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