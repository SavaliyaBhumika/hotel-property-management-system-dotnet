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
    public class RightsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public ApiResult GetRights(string companyID, string moduleName_Term, string subModuleName)
        {
            SearchRightsVM input = new SearchRightsVM();
            input.CompanyID = companyID;
            input.ModuleName_Term = moduleName_Term;
            input.SubModuleName = subModuleName; 
            input.PageNum = 1;
            input.PageSize = 100;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.RightsAPIRequest.GetRightsList);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    if (apiresult.Data != null)
                    {
                        apiresult.Data = JsonConvert.DeserializeObject<List<RightsModel>>(apiresult.Data.ToString());
                    }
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