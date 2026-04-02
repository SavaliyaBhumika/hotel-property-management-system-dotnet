using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;
using PMS.Models;

namespace PMS.Controllers
{
    public class CompanyConfigController : BaseController
    {
        private ProjectTermController _projectTermController;
        public CompanyConfigController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;
        }
        public IActionResult Index()
        {
            //var right = HttpContext.Session.getUserRight();
            //List<RoleRightModel> userRight = JsonConvert.DeserializeObject<List<RoleRightModel>>(right.ToString());
            //ViewBag.UserRight = userRight.Where(c => c.MenuName == clsCommon.GetEnumDescription(Enums.Menuname.CompanyConfig)).ToList();

            return View();
        }

        public PartialViewResult CompanyConfigList(DefaultCompanyModel model)
        {
            ApiResult apiResult = new ApiResult();
            var response = new CompanyConfigViewModel();

            string DateFormat = clsCommon.GetEnumDescription(Enums.TermCategory.DateFormat);
            string Currency = clsCommon.GetEnumDescription(Enums.TermCategory.Currency);
            string TimeFormat = clsCommon.GetEnumDescription(Enums.TermCategory.TimeFormat);

            string concatProjectTerm = string.Concat(DateFormat, Currency, TimeFormat);


            var projectTermResult = _projectTermController.GetProjectTermByCategoryName(concatProjectTerm, model.Token).Data as List<ProjectTermResultVM>;

            if (projectTermResult != null)
            {
                response.DateFormat_Tern = projectTermResult.Where(c => c.CategoryName == DateFormat).ToList();
                response.Currency_Term = projectTermResult.Where(c => c.CategoryName == Currency).ToList();
                response.TimeFormat_Term = projectTermResult.Where(c => c.CategoryName == TimeFormat).ToList(); 
            }


            ApiResult apiresults = new ApiResult();
            try
            {
                var url = string.Format(clsCommon.GetEnumDescription(Enums.CompanyConfigAPIRequest.GetCompanyConfigById), model.CompanyID);

                apiResult = CommonService.CallWebAPIMethod(url, null, clsCommon.GetEnumDescription(Enums.MethodType.Get), model.Token);

                if (apiResult.Success)
                {
                    response.configModel = JsonConvert.DeserializeObject<CompanyconfigResultVM>(apiResult.Data.ToString());
                    response.configModel.jsonOldData = JsonConvert.SerializeObject(response.configModel);
                    apiResult.Success = true;
                }

            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = apiResult.Message;

            }
            return PartialView("_CompanyConfigList", response);

        }


    }
}