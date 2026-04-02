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

namespace PMS.Controllers
{
    public class EmailConfigController : BaseController
    {
        public IActionResult EmailConfigList()
        {
            return View();
        }

        public PartialViewResult EmailConfigCreate(String companyId, String emailConfigId, bool isNew)
        {
            //   var model = new EmailtemplateModel();

            SearchEmailConfigVM model = new SearchEmailConfigVM();
            var response = new EmailConfigResultVm();

            if (!isNew)
            {
                model.EMailAccountID = emailConfigId;
                model.PageNum = 1;
                model.PageSize = 50;
                model.CompanyID = companyId;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.EmailConfigAPIRequest.GetEmailConfigByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<EmailConfigResultVm>(apiresult.Data.ToString());

                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }

            return PartialView("_EmailConfigCreate", response);
        }
    }
}