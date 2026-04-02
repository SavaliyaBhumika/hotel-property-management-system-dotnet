using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;
using DBconnection.Helpers;
using System.Security.Claims;

namespace PMS.Controllers
{
    public class UserRoleController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserRoleController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public IActionResult Index()
        {

            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            SearchUserVM model = new SearchUserVM();
            model.CompanyID = companyID;
            model.PageNum = 1;
            model.PageSize = 500;
            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserList);
                    var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                    var response = new List<UserModel>();
                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<List<UserModel>>(apiresult.Data.ToString());
                        apiresult.Data = response;
                        return View(apiresult.Data);
                    }
                    else
                    {
                        apiresult.Data = response;
                        TempData["Message"] = apiresult.Message;
                        return View(apiresult.Data);
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, apiresult);
            }

        }

        
        public ApiResult GetUserRoleByID(string companyID, string propertyID, string userID, string roleID, string userRoleID, string token=null)
        {
            SearchUserRoleVM input = new SearchUserRoleVM();
            input.CompanyID = companyID;
            input.PropertyID = propertyID;
            input.UserID = userID;
            input.RoleID = roleID;
            input.UserRoleID = userRoleID;
            input.PageNum = 1;
            input.PageSize = 100;  
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.UserRoleAPIRequest.GetUserRoleByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                     if (apiresult.Data != null)
                    {
                        apiresult.Data = JsonConvert.DeserializeObject<List<UserRoleResultVM>>(apiresult.Data.ToString());
                    } 
                }
                return apiresult;
            }
            catch (Exception ex)
            {
                apiresult.Message = ex.Message;
                return apiresult;
            }
        }

    }
}