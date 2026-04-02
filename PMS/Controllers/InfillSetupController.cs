using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;

using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class InfillSetupController : BaseController
    {
        public IActionResult InfillSetupList()
        {
           return View();
        }

        public PartialViewResult AddInfillSetup(String companyId, String termID,String termCategoryId, bool isNew)
        {
            SearchProjectTermVM model = new SearchProjectTermVM();
            var response = new ProjectTermModel();

            if (!isNew)
            {
                model.TermID = termID;
                model.PageNum = 1;
                model.PageSize = 50;
                model.CompanyID = companyId;
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.ProjectTermControllerAPIRrquest.GetProjectTermByID);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<ProjectTermResultVM>(apiresult.Data.ToString());

                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }
            }
            else
            {
                response.TermCategoryID = termCategoryId;
            }

            return PartialView("_AddInfillSetup", response);
        }


        //[HttpPost]
        //public JsonResult GetCustomers()
        //{
        //    try
        //    {
        //        var draw = Request.Form["draw"].FirstOrDefault();
        //        var start = Request.Form["start"].FirstOrDefault();
        //        var length = Request.Form["length"].FirstOrDefault();
        //        var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
        //        var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
        //        var searchValue = Request.Form["search[value]"].FirstOrDefault();
        //        int pageSize = length != null ? Convert.ToInt32(length) : 0;
        //        int skip = start != null ? Convert.ToInt32(start) : 0;
        //        int recordsTotal = 0;
        //        List<ProjectTermModel> customerData = ReturnCustomerlist();

        //        //if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortColumnDirection)))
        //        //{
        //        //    customerData = customerData.OrderBy(sortColumn + " " + sortColumnDirection);
        //        //}

        //        recordsTotal = customerData.Count();
        //        var data = customerData.Skip(skip).Take(pageSize).ToList();
        //        var jsonData = new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data };
        //        return Json(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}
 

        public IActionResult InfillSetupCreate(string TermCategoryID)
        {
            ProjectTermModel model = new ProjectTermModel();
            model.TermCategoryID = TermCategoryID;
            
            return View(model);
        }

        [HttpGet]
        public IActionResult InfillSetupEdit(string termID, string CompanyID)
        {
            SearchProjectTermVM model = new SearchProjectTermVM();
            model.TermID = termID;
            model.CompanyID = CompanyID;
            model.PageNum = 1;
            model.PageSize = 10;
            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.ProjectTermControllerAPIRrquest.GetProjectTermByID);

                    var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                    var response = new ProjectTermResultVM();
                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<ProjectTermResultVM>(apiresult.Data.ToString());
                        apiresult.Data = response;
                    }
                    else
                    { 
                        TempData["Message"] = apiresult.Message;
                    }
                    return View(response); 

                }
            }
            catch(Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, apiresult);
            } 
        }

        [HttpPost]
        public IActionResult InsertProjectTerm([FromForm]ProjectTermModel input)
        { 

            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.ProjectTermAPIRrquest.InsertProjectTerm);

                    var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                    var response = new ProjectTermModel();
                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<ProjectTermModel>(apiresult.Data.ToString());


                        apiresult.Data = response;
                        apiresult.Success = true;
                        apiresult.Message = "Record Fetch Successfully";
                        ViewBag.apiresult = JsonConvert.SerializeObject(apiresult);
                        return View(apiresult.Data);
                    }
                    else
                    {
                        apiresult.Data = response;
                        ViewBag.apiresult = JsonConvert.SerializeObject(apiresult);
                        return View(apiresult.Data);
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, apiresult);
            }
        }

        [HttpPost]
        public IActionResult UpdateProjectTerm([FromForm]ProjectTermModel input)
        { 

            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.ProjectTermControllerAPIRrquest.UpdateProjectTerm);

                    var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                    var response = new ProjectTermModel();
                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<ProjectTermModel>(apiresult.Data.ToString());


                        apiresult.Data = response;
                        apiresult.Success = true;
                        apiresult.Message = "Record Fetch Successfully";
                        ViewBag.apiresult = JsonConvert.SerializeObject(apiresult);
                        return View(apiresult.Data);
                    }
                    else
                    {
                        apiresult.Data = response;
                        ViewBag.apiresult = JsonConvert.SerializeObject(apiresult);
                        return View(apiresult.Data);
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, apiresult);
            }
        }
    }
}