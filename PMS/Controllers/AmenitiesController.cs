using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class AmenitiesController :BaseController
    {
        private ProjectTermController _projectTermController;

        public AmenitiesController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;
        }

        public IActionResult AmenitiesList()
        {
            return View();
        }
        [HttpPost]
        public PartialViewResult AttributeCreate(String companyId, String propertyid, String Attributeid, bool isNew)
        {
            SearchAttributesVM model = new SearchAttributesVM();
            var response = new AttributesViewModel();
            var attribute = new AttributesModel();

            var MapAttributeNameTerm = _projectTermController.GetProjectTermByCategoryName(  clsCommon.GetEnumDescription(Enums.TermCategory.MapAttributeName_Term)).Data as List<ProjectTermResultVM>;
            response.MapAttributeNameTerm = MapAttributeNameTerm;

            if (!isNew)
            {
                model.CompanyID = companyId;
                model.PropertyID = propertyid;
                model.AttributeID = Attributeid;
                model.PageNum = 1;
                model.PageSize = 500;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.AmenitiesAPIRequest.GetAttributeByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {

                    response = JsonConvert.DeserializeObject<AttributesViewModel>(apiresult.Data.ToString());

                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    response.MapAttributeNameTerm = MapAttributeNameTerm;
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }
            return PartialView("_AttributeCreate", response);
        }

        [HttpPost]
        public PartialViewResult FeaturesCreate(String companyId, String propertyid, String Featureid, bool isNew)
        {
            SearchFeaturesVM model = new SearchFeaturesVM();
            var response = new FeaturesViewModel();
            var attribute = new AttributesModel();

            var MapFeatureNameTerm = _projectTermController.GetProjectTermByCategoryName(  clsCommon.GetEnumDescription(Enums.TermCategory.MapFeatureName_Term)).Data as List<ProjectTermResultVM>;
            response.MapFeatureNameTerm = MapFeatureNameTerm;

            if (!isNew)
            {
                model.CompanyID = companyId;
                model.PropertyID = propertyid;
                model.FeatureID = Featureid;
                model.PageNum = 1;
                model.PageSize = 500;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.AmenitiesAPIRequest.GetFeatureByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<FeaturesViewModel>(apiresult.Data.ToString());
                     response.jsonOldData = JsonConvert.SerializeObject(response);
                    response.MapFeatureNameTerm = MapFeatureNameTerm;
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }
            return PartialView("_FeaturesCreate", response);
        }

    }
}