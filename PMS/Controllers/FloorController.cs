using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{

    public class FloorController : BaseController
    {
        private ProjectTermController _projectTermController;
        public FloorController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;
        }
        public IActionResult FloorList()
        {
            return View();
        }

        public PartialViewResult FloorCreate(String companyId, String propertyid,String Floorid, bool isNew)
        {
            //   var model = new EmailtemplateModel();

            SearchFloorVM model = new SearchFloorVM();
            var response = new FloorViewModel();
            var floor = new FloorModel();

            var mapFloorName = _projectTermController.GetProjectTermByCategoryName( clsCommon.GetEnumDescription(Enums.TermCategory.Floor)).Data as List<ProjectTermResultVM>;
            response.MapFloorName = mapFloorName;

            if (!isNew)
            {
                model.CompanyID = companyId;
                model.PropertyID = propertyid;
                model.FloorID = Floorid;
                model.PageNum = 1;
                model.PageSize = 500;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.FloorAPIRequest.GetFloorByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<FloorViewModel>(apiresult.Data.ToString());
                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    response.MapFloorName = mapFloorName;
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }

            return PartialView("_FloorCreate", response);
        }
        
    }
}