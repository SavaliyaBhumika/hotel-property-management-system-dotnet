using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PMS.Models;
using DBconnection.Helpers;
using Common.Helpers;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using DBconnection.Model.ViewModel;

namespace PMS.Controllers
{
    public class LoginController : Controller
    {
        public static IHttpContextAccessor _httpContextAccessor;
        public LoginController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private static readonly HttpClient client = new HttpClient();
        public IActionResult Login()
        {
            LoginModel model = new LoginModel();
            var principal = HttpContext.User as ClaimsPrincipal;
            model.UserName = Convert.ToString(principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value);
            model.Password = Convert.ToString(principal?.Claims.FirstOrDefault(c => c.Type == "Password")?.Value);
            model.RememberMe = Convert.ToBoolean(principal?.Claims.FirstOrDefault(c => c.Type == "RememberMe")?.Value);
            //var props = new AuthenticationProperties();
            //if (!string.IsNullOrEmpty(model.UserName) && !string.IsNullOrEmpty(model.UserName))
            //{
            //    return RedirectToAction("CheckLogin", "Login", new LoginModel { UserName = model.UserName, Password = model.Password });
            //}
            return View(model);
        }

        public IActionResult CheckLogin(LoginModel model)
        {
            var apiresult = new ApiResult();
            var apiresult1 = new ApiResult();
            var apiRight = new ApiResult();

            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.AccountAPIRequest.Login);
                    var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                    var response = new LoginResultVM();
                    var response1 = new CompanyconfigResultVM();
                    //var userRight = new List<RightsModel>();

                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<LoginResultVM>(apiresult.Data.ToString());
                        // for Company Configuration
                        var configUrl = clsCommon.GetEnumDescription(Enums.CompanyConfigAPIRequest.GetCompanyConfigById);
                        String GetConfigURL = string.Format(configUrl, response.CompanyID);
                        apiresult1 = CommonService.CallWebAPIMethod(GetConfigURL, null, clsCommon.GetEnumDescription(Enums.MethodType.Get));

                        //for User Role Right

                        //var rightUrl = clsCommon.GetEnumDescription(Enums.CompanyConfigAPIRequest.GetCompanyConfigById);
                        //var rightData = JsonConvert.SerializeObject(model, Formatting.Indented);
                        //apiRight = CommonService.CallWebAPIMethod(rightUrl, rightData, clsCommon.GetEnumDescription(Enums.MethodType.Get));

                        if (apiresult1.Success)
                        {
                            response1 = JsonConvert.DeserializeObject<CompanyconfigResultVM>(apiresult1.Data.ToString());
                            //userRight = JsonConvert.DeserializeObject<List<RightsModel>>(apiRight.Data.ToString());
                            response.companyconfig = response1;
                            //response.UserRight = userRight;
                        }

                        #region cookie store

                        if (model.RememberMe)
                        {
                            var claims = new List<Claim>();

                            claims.Add(new Claim(ClaimTypes.Name, model.UserName));
                            claims.Add(new Claim("Password", model.Password));
                            claims.Add(new Claim("RememberMe", model.RememberMe.ToString()));
                            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            var principal = new ClaimsPrincipal(identity);
                            var props = new AuthenticationProperties();
                            props.IsPersistent = model.RememberMe;
                            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props).Wait();
                        }

                        #endregion
                        apiresult.Data = response;
                        //HttpContext.Session.SetUserSession(response);

                        _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyToken", response.Access_Token);
                        _httpContextAccessor.HttpContext.Response.Cookies.Append("CompanyID", response.CompanyID);
                        _httpContextAccessor.HttpContext.Response.Cookies.Append("UserId", response.UserID);
                        _httpContextAccessor.HttpContext.Response.Cookies.Append("UserName", response.UserName);                //var tokenclaims = new List<Claim>();
                        _httpContextAccessor.HttpContext.Response.Cookies.Append("DisplayuserName", response.DisplayUserName);
                        _httpContextAccessor.HttpContext.Response.Cookies.Append("Designation_Term", response.Designation_Term);
                        _httpContextAccessor.HttpContext.Response.Cookies.Append("IsCompanyAdmin", response.IsCompanyAdmin.ToString());                //var tokenclaims = new List<Claim>();
                        _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyName", "");
                        _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyID", "");

                        return Json(apiresult);
                    }
                    else
                    {
                        return Json(apiresult);
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, apiresult);
            }
        }

        public JsonResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            //HttpContext.Session.clearAllSession();

            _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyToken","");
            _httpContextAccessor.HttpContext.Response.Cookies.Append("CompanyID", "");
            _httpContextAccessor.HttpContext.Response.Cookies.Append("UserId", "");
            _httpContextAccessor.HttpContext.Response.Cookies.Append("UserName", "");                //var tokenclaims = new List<Claim>();
            _httpContextAccessor.HttpContext.Response.Cookies.Append("DisplayuserName", "");
            _httpContextAccessor.HttpContext.Response.Cookies.Append("Designation_Term", "");
            _httpContextAccessor.HttpContext.Response.Cookies.Append("IsCompanyAdmin", "");                //var tokenclaims = new List<Claim>();
            _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyName", "");
            _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyID", "");

            return Json(true);
        }

        public IActionResult ForgetPassword()
        {
            return View();
        }

        public ApiResult GetRegenerateToken(TokeModel input)
        {
            var apiresult = new ApiResult();

            try
            {
                var url = clsCommon.GetEnumDescription(Enums.AccountAPIRequest.ReGenerateToken);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                var response = new RefreshTokenResult();

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<RefreshTokenResult>(apiresult.Data.ToString());
                    response.PropertyName = string.IsNullOrEmpty(input.PropertyName) ? string.Empty : input.PropertyName;

                    //HttpContext.Session.SetRefreshTokenWithRole(response);
                }
                var configuration = new ReservationConfigModel();

                ReservationConfigVM ReConfig = new ReservationConfigVM();
                ReConfig.PageNum = 1;
                ReConfig.PageSize = 50;
                var ApiResConfigOutput = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.reservationconfigAPIRequest.GetReservationConfigById), JsonConvert.SerializeObject(ReConfig, Formatting.Indented), clsCommon.GetEnumDescription(Enums.MethodType.Post),response.Token);
                if (ApiResConfigOutput.Success)
                {
                    if (ApiResConfigOutput.Data != null)
                    {
                        configuration = JsonConvert.DeserializeObject<ReservationConfigModel>(ApiResConfigOutput.Data.ToString());
                        if (configuration == null)
                        {
                            configuration = new ReservationConfigModel();
                        }
                    }
                }
                _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyName", response.PropertyName);
                _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyToken", response.Token);
                _httpContextAccessor.HttpContext.Response.Cookies.Append("PropertyID", (String.IsNullOrEmpty(input.DefaultPropertyID)? "": input.DefaultPropertyID));                //var tokenclaims = new List<Claim>();

                apiresult.Data = new { response = response, configuration = configuration };
            }
            catch (Exception ex)
            {
                apiresult.Message = ex.Message;
                apiresult.Success = false;
            }

            return apiresult;
        }
    }
}