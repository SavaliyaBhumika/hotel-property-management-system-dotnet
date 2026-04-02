
using System;
using System.Collections.Generic;
using System.Linq;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;

namespace PMS.Areas.frontdesk.Controllers
{
    public class DashboardController : Controller
    {
        private ProjectTermController _projectTermController;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public DashboardController(ProjectTermController projectTermController, IHttpContextAccessor httpContextAccessor)
        {
            _projectTermController = projectTermController;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Index()
        {
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", "").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            return View();
        }
        public PartialViewResult Statuspopupbox(string companyID, string propertyID, DateTime toDaysDate, bool isNew)
        {
            ToDaysStatusModel model = new ToDaysStatusModel();
            SearchToDaysStatusVM input = new SearchToDaysStatusVM();

            input.CompanyID = companyID;
            input.PropertyID = propertyID;
            input.ToDaysDate = toDaysDate;
            //input.PageNum = 1;
            //input.PageSize = 150;
            ApiResult apiresult = new ApiResult();

            var response = new List<dynamic>();
            try
            {
                apiresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.WidgetAPIRequest.GetToDaysStatusList),
                    JsonConvert.SerializeObject(input, Newtonsoft.Json.Formatting.Indented),
                    clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.ToString());
                    //model.Accountlist = response.Where(c => c.HardCodeNo == 1).ToList();
                    //model.Paymentlist = response.Where(c => c.HardCodeNo == 3 && c.AccountPurpose_Term == "MOP").ToList();
                    apiresult.Data = response;

                    apiresult.Success = true;
                }


            }
            catch (Exception ex)
            {
                apiresult.Message = ex.Message;
            }

            return PartialView("_Statuspopupbox", response);
        }

        public PartialViewResult roombox()
        {
            return PartialView("_roombox");
        }

        public PartialViewResult arrivaldeparturepopup()
        {
            return PartialView("_arrivaldeparturepopup");
        }

        public IActionResult UnAuthorized()
        {
            return View();

        }
    }

}