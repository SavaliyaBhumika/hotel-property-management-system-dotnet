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
    public class ProjectTermController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public ApiResult GetProjectTermByCategoryName(  string categoryName, string token=null)
        {
            SearchProjectTermVM input = new SearchProjectTermVM();  
            input.CategoryName = categoryName; 
            input.PageNum = 1;
            input.PageSize = 1500;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.ProjectTermAPIRrquest.GetProjectTermDDL);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                var response = new List<ProjectTermResultVM>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<ProjectTermResultVM>>(apiresult.Data.ToString());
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

        public ApiResult GetProjectTermList(string categoryName, string token = null)
        {
            SearchProjectTermVM input = new SearchProjectTermVM();
            input.CategoryName = categoryName;
            input.PageNum = 1;
            input.PageSize = 1500;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.ProjectTermAPIRrquest.GetProjectTermList);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                var response = new List<ProjectTermResultVM>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<ProjectTermResultVM>>(apiresult.Data.ToString());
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