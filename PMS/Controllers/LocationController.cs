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
    public class LocationController : BaseController
    {
        private ProjectTermController _projectTermController;
        public LocationController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;
        }
        public IActionResult LocationList()
        {
            return View();
        }

        [HttpPost]
        public PartialViewResult LocationPoint(String companyId, String transactionPointID,string PropertyID, bool isNew)
        {
            SearchTransactionpointVM model = new SearchTransactionpointVM();
            var response = new TransactionpointViewModel();
            //var floor = new FloorModel();

            var LocationTerm = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.Locations)).Data as List<ProjectTermResultVM>;
            response.LocationTerm = LocationTerm;
            var MapTransPointNameTerm = _projectTermController.GetProjectTermByCategoryName( clsCommon.GetEnumDescription(Enums.TermCategory.MapTransPointName)).Data as List<ProjectTermResultVM>;
            response.MapTransPointNameTerm = MapTransPointNameTerm;

            if (!isNew)
            {
                model.CompanyID = companyId;
                model.PropertyID = PropertyID;
                model.TransactionPointID = transactionPointID;
                model.PageNum = 1;
                model.PageSize = 500;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.TransactionPointAPIRequest.GetTransactionPointByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<TransactionpointViewModel>(apiresult.Data.ToString());
                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    response.LocationTerm = LocationTerm;
                    response.MapTransPointNameTerm = MapTransPointNameTerm;
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }
            return PartialView("_LocationPoint", response);
        }
    }
}