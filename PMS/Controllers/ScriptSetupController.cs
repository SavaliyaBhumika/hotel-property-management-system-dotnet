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
    public class ScriptSetupController : BaseController
    {
        //private ProjectTermController _projectTermController;


        //public ScriptSetupController(ProjectTermController projectTermController)
        //{
        //    _projectTermController = projectTermController;
           
        //}
        public IActionResult ScriptSetupList()
        {
            return View();
        }

        public PartialViewResult AddScriptSetup(string companyId, string SOPId, bool isNew)
        {
            SOPVM model = new SOPVM();
            SearchRightsVM input = new SearchRightsVM();
            var response = new SOPViewModel();
            List<ModuleNames> model1 = new List<ModuleNames>();
            List<MenuNames> obj = new List<MenuNames>();
            var apiresult = new ApiResult();
            var apiresult1 = new ApiResult();
            var apiresult2 = new ApiResult();
            try
            {
                input.CompanyID = companyId;
                //model1.PropertyID = propertyid;
                input.PageNum = 1;
                input.PageSize = 100;

                var url1 = clsCommon.GetEnumDescription(Enums.RightsAPIRequest.GetModuleList);
                String GetConfigURL = string.Format(url1, companyId);
                //var jsonData1 = JsonConvert.SerializeObject(companyId, Formatting.Indented);
                apiresult1 = CommonService.CallWebAPIMethod(GetConfigURL, null, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                model1 = JsonConvert.DeserializeObject<List<ModuleNames>>(apiresult1.Data.ToString());
                response.ModuleTerm = model1;
                //response.SOPTypeTerm = model1.Where(c => c.MenuName == clsCommon.GetEnumDescription(Enums.Rights.MenuName)).ToList();


                if (!isNew)
                {
                    model.SOPID = SOPId;
                    model.CompanyID = companyId;
                    model.PageNum = 1;
                    model.PageSize = 50;


                    var url = clsCommon.GetEnumDescription(Enums.SOPAPIRequest.SOPByID);
                    var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));



                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<SOPViewModel>(apiresult.Data.ToString());

                        var url2 = clsCommon.GetEnumDescription(Enums.RightsAPIRequest.GetMenuList);
                        String setMenuURL = string.Format(url2, companyId, response.Module_Term);
                        apiresult2 = CommonService.CallWebAPIMethod(setMenuURL, null, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                        response.menuNameList = JsonConvert.DeserializeObject<List<MenuNames>>(apiresult2.Data.ToString());

                        response.jsonOldData = JsonConvert.SerializeObject(response);
                        response.ModuleTerm = model1;

                        apiresult.Data = response;
                    }
                    else
                    {
                        apiresult.Data = response;
                        TempData["Message"] = apiresult.Message;
                    }

                }

                return PartialView("_AddScriptSetup", response);
            }
            catch (Exception)
            {
                return PartialView("_AddScriptSetup", response);
            }
        }
    }
}