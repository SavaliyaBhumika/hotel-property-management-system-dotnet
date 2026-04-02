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

namespace PMS.Areas.backoffice.Controllers
{
    public class WarehouseController : Controller
    {
        public IActionResult WarehouseList()
        {
            return View();
        }

        public PartialViewResult Warehouse(string companyId, string propertyid, string WarehouseID, bool isNew)
        {
            Warehouse model = new Warehouse();

            if (!isNew)
            {
                SearchWarehouseVM modellist = new SearchWarehouseVM();
                modellist.WarehouseID = WarehouseID;
                modellist.CompanyID = companyId;
                modellist.PageNum = 1;
                modellist.PageSize = 100;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.WarehouseAPIRequest.GetWarehouseGetById);
                var jsonData = JsonConvert.SerializeObject(modellist, Newtonsoft.Json.Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    model = JsonConvert.DeserializeObject<Warehouse>(apiresult.Data.ToString());

                }
                else
                {
                    apiresult.Data = model;
                    TempData["Message"] = apiresult.Message;
                }

            }
            return PartialView("_Warehouse", model);
        }


        public IActionResult LocationsList()
        {
            return View();
        }
        public PartialViewResult Locations(string companyId, string propertyid, string LocationID, bool isNew)
        {
            LocationsViewModel model = new LocationsViewModel();
            SearchWarehouseVM modellist = new SearchWarehouseVM();
            
            modellist.CompanyID = companyId;
            modellist.PageNum = 1;
            modellist.PageSize = 100;
            var apiresult = new ApiResult();

            var url = clsCommon.GetEnumDescription(Enums.WarehouseAPIRequest.GetWarehouseList);
            var jsonData = JsonConvert.SerializeObject(modellist, Newtonsoft.Json.Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                model.wherehoueslist = JsonConvert.DeserializeObject<List<Warehouse>>(apiresult.Data.ToString());

            }
            else
            {
                apiresult.Data = model;
                TempData["Message"] = apiresult.Message;
            }

            if (!isNew)
            {
                SearchlocationsVM modellist1 = new SearchlocationsVM();
                modellist1.LocationID = LocationID;
                modellist1.CompanyID = companyId;
                modellist1.PageNum = 1;
                modellist1.PageSize = 100;
                var apiresult1 = new ApiResult();

                var url1 = clsCommon.GetEnumDescription(Enums.WarehouseAPIRequest.GetlocationsGetById);
                var jsonData1 = JsonConvert.SerializeObject(modellist1, Newtonsoft.Json.Formatting.Indented);
                apiresult1 = CommonService.CallWebAPIMethod(url1, jsonData1, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    model.locations = JsonConvert.DeserializeObject<Locations>(apiresult1.Data.ToString());

                }
                else
                {
                    apiresult.Data = model;
                    TempData["Message"] = apiresult.Message;
                }

            }

            return PartialView("_Locations", model);
        }
    }
}