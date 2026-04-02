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
    public class WingController : BaseController
    {
        private ProjectTermController _projectTermController;
        private FloorController _floorController;
        public WingController(ProjectTermController projectTermController,FloorController floorcontroller)
        {
            _projectTermController = projectTermController;
            _floorController = floorcontroller;
        }
        public IActionResult WingList()
        {
            return View();
        }
        public PartialViewResult WingCreate(String companyId, String propertyid, String wingId, bool isNew)
        {
            //   var model = new EmailtemplateModel();

            SearchWingVM model = new SearchWingVM();
            SearchFloorVM floormodel = new SearchFloorVM();
            List<FloorModel> listFloor = new List<FloorModel>();
            var response = new WingViewModel();
            var apiresult1 = new ApiResult();

            floormodel.CompanyID = companyId;
            floormodel.PropertyID = propertyid;
            floormodel.PageNum = 1;
            floormodel.PageSize = 100;

            var url1 = clsCommon.GetEnumDescription(Enums.FloorAPIRequest.GetFloorList);
            var jsonData1 = JsonConvert.SerializeObject(floormodel, Formatting.Indented);
            apiresult1 = CommonService.CallWebAPIMethod(url1, jsonData1, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            listFloor = JsonConvert.DeserializeObject<List<FloorModel>>(apiresult1.Data.ToString());
            response.floorList = listFloor;

            var mapWingName = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.Wing)).Data as List<ProjectTermResultVM>;
            response.MapWingName = mapWingName;

            if (!isNew)
            {
                model.CompanyID = companyId;
                model.PropertyID = propertyid;
                model.WingID = wingId;
                model.PageNum = 1;
                model.PageSize = 500;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.WingAPIRequest.GetWingByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<WingViewModel>(apiresult.Data.ToString());

                    for(var i = 0; i < listFloor.Count; i++)
                    {
                        bool IsFind = response.wingFloorList.Where(c => c.FloorID == listFloor[i].FloorID).Any();
                        listFloor[i].IsCheckedFloor = IsFind;
                        if (IsFind == true)
                        {
                            listFloor[i].IsCheckedFloor = response.wingFloorList.Where(c => c.FloorID == listFloor[i].FloorID).Any();
                        }
                    }

                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    response.MapWingName = mapWingName;
                    response.floorList = listFloor;
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }

            return PartialView("_WingCreate", response);
        }
    }
}