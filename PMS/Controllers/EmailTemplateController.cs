using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class EmailTemplateController : BaseController
    {
        public IActionResult EmailTemplateList()
        {
            return View();
        }

        [HttpPost]
        public PartialViewResult EmailTemplateCreate(String companyId,String emailTemplateId,bool isNew)
        {
            //   var model = new EmailtemplateModel();

            SearchEmailTempleteVM model = new SearchEmailTempleteVM();
            SearchEmailConfigVM input = new SearchEmailConfigVM();
            model.EMailTemplateID = emailTemplateId;
            model.PageNum = 1;
            model.PageSize = 50;
            if(!isNew)
            {
                model.CompanyID = companyId;
            }
            input.CompanyID = companyId;
            input.PageNum = 1;
            input.PageSize = 50;

            var apiresult = new ApiResult();
            var apiresult1 = new ApiResult();

            var url = clsCommon.GetEnumDescription(Enums.EmailTemplateAPIRequest.GetEmailTemplateByID);
            var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            var url1 = clsCommon.GetEnumDescription(Enums.EmailConfigAPIRequest.GetEmailConfigList);
            var jsonData1 = JsonConvert.SerializeObject(input, Formatting.Indented);
            apiresult1 = CommonService.CallWebAPIMethod(url1, jsonData1, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            var response = new EmailTemplateResultVM();
            var response1 = new List<EmailConfigResultVm>();
            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<EmailTemplateResultVM>(apiresult.Data.ToString());

                response.jsonOldData = JsonConvert.SerializeObject(response);
                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }
            if (apiresult1.Success)
            {
                response1 = JsonConvert.DeserializeObject<List<EmailConfigResultVm>>(apiresult1.Data.ToString());
                 response.jsonOldData = JsonConvert.SerializeObject(response);
                apiresult1.Data = response1;
            }
            response.CompanyID = companyId;
            response.EmailConfig = response1;
            return PartialView("_EmailTemplateCreate", response);
        }
    }
}