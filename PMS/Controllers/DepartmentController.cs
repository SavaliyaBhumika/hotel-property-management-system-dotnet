using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Helpers;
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
    public class DepartmentController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment; 

        public DepartmentController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment; 
        }
        public IActionResult DepartmentList()
        {
            return View();
        }


        [HttpPost]
        public PartialViewResult CreateDepartment(String companyId, String departmentID, bool isNew)
        {
            SearchDepartmentModelVM model = new SearchDepartmentModelVM();
            var response = new DepartmentModel();

            if (!isNew)
            {
               model.DepartmentID = departmentID;
               model.PageNum = 1;
               model.PageSize = 50;
                model.CompanyID = companyId;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.DepartmentAPIRequest.GetDepartmentByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<DepartmentModel>(apiresult.Data.ToString());

                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }

            return PartialView("_CreateDepartment", response);
        }
         

        public List<DepartmentModel> DepartmentDDL(string companyID)
        { 
            SearchDepartmentModelVM model = new SearchDepartmentModelVM();
            model.CompanyID = companyID;
            model.PageNum = 1;
            model.PageSize = 100;
            var departmentList =  new List<DepartmentModel>();
            var apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.DepartmentAPIRequest.GetDepartmentList);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    departmentList = JsonConvert.DeserializeObject<List<DepartmentModel>>(apiresult.Data.ToString());

                }
                return departmentList;
            }
            catch(Exception)
            {
                return departmentList;
            } 
        }


    }
}