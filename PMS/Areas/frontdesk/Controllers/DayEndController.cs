using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PMS.Areas.frontdesk.Controllers
{
    public class DayEndController : Controller
    {
        public IActionResult DayEnd()
        {
            var response = new DayEndListModal();
            var apiresult = new ApiResult();


            var url = clsCommon.GetEnumDescription(Enums.DayEndAPIRequest.GetDayEndList);
            apiresult = CommonService.CallWebAPIMethod(url, null, clsCommon.GetEnumDescription(Enums.MethodType.Get));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<DayEndListModal>(apiresult.Data.ToString());
                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }
            return View(response);
        }
        public IActionResult DayEndHistory()
        {
            var response = new List<dynamic>();
            var apiresult = new ApiResult();


            var url = clsCommon.GetEnumDescription(Enums.DayEndAPIRequest.DayEndHistory);
            apiresult = CommonService.CallWebAPIMethod(url, null, clsCommon.GetEnumDescription(Enums.MethodType.Get));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.ToString());
                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }
            return PartialView("_DayEndHistory",response);
        }
            
    }
}