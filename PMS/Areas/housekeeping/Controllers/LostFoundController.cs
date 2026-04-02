using System.Collections.Generic;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;

namespace PMS.Areas.housekeeping.Controllers
{
    public class LostFoundController : Controller
    {
        private ProjectTermController _projectTermController;

        public LostFoundController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;

        }

        public IActionResult List()
        {
            ViewBag.lstLostFoundStatus = clsCommon.GetLostFoundStatusItems();

            ViewBag.LostFoundTypeTerm = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.LostFoundItem)).Data as List<ProjectTermResultVM>;

            return View();
        }

        public PartialViewResult LostFoundDetails(string CompanyId, string PropertyId, string LostFoundId, bool isNew)
        {
            LostFoundViewModel obj = new LostFoundViewModel();

            ViewBag.lstLostFoundStatus = clsCommon.GetLostFoundStatusItems();

            if (!string.IsNullOrEmpty(LostFoundId) && !isNew)
            {
                obj.LostFound.CompanyID = CompanyId;
                obj.LostFound.PropertyID = PropertyId;
                obj.LostFound.LostFoundID = LostFoundId;

                var apiresult = new ApiResult();
                apiresult.Data = new LostFoundViewModel();
                SearchLostFoundVM input = new SearchLostFoundVM();
                input.LostFoundID = LostFoundId;

                var url = clsCommon.GetEnumDescription(Enums.LostFoundAPIRequest.GetLostFoundDetailsByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    obj = JsonConvert.DeserializeObject<LostFoundViewModel>(apiresult.Data.ToString());
                }
            }

            obj.LostFoundTypeTerm = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.LostFoundItem)).Data as List<ProjectTermResultVM>;


            return PartialView("_LostFoundDetails",obj);
        }
    }
}