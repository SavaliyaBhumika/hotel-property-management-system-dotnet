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
    public class PrintPageController : Controller
    {
        public IActionResult ViewPolicyDetail(string token, string SOPId)
        {
            SOPVM model = new SOPVM();
            var apiresult = new ApiResult();
            var response = new SOPViewModel();

            model.SOPID = SOPId;
            model.PageNum = 1;
            model.PageSize = 50;

            var url = clsCommon.GetEnumDescription(Enums.SOPAPIRequest.SOPByID);
            var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<SOPViewModel>(apiresult.Data.ToString());
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return View(response);
        }
    }
}