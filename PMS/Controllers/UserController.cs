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
using PMS.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace PMS.Controllers
{
    public class UserController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserRoleController _userRoleController;
        private readonly ProjectTermController _projectTermController;
        private readonly PropertyController _propertyController;
        private readonly RoleController _roleController;

        public UserController(IHttpContextAccessor httpContextAccessor, UserRoleController userRoleController, ProjectTermController projectTermController, PropertyController propertyController, RoleController roleController)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRoleController = userRoleController;
            _projectTermController = projectTermController;
            _propertyController = propertyController;
            _roleController = roleController;
        }
        public IActionResult Index()
        {
            return View();
        }

        public PartialViewResult UserList(SearchUserVM input)
        {
            SearchUserVM model = new SearchUserVM();
            model.CompanyID = input.CompanyID;
            model.PageNum = 1;
            model.PageSize = 500;
            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = Constants.ErrorMessage.InvalidUserObjectSentClient;
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserList);
                    var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), input.Token);
                    var response = new List<UserModel>();
                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<List<UserModel>>(apiresult.Data.ToString());
                        apiresult.Data = response;
                    }
                    else
                    {
                        apiresult.Data = response;
                        TempData["ErrorMessage"] = apiresult.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return PartialView("_UserList", apiresult.Data);
        }

        public IActionResult Edit(SearchUserVM input)
        {
            UserViewModel result = new UserViewModel();
            input.PageNum = 1;
            input.PageSize = 500;
            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserByID);
                    var userJsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, userJsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), input.Token);
                    var userResponse = new UserModel();
                    if (apiresult.Success)
                    {
                        userResponse = JsonConvert.DeserializeObject<UserModel>(apiresult.Data.ToString());
                        userResponse.jsonOldData = JsonConvert.SerializeObject(userResponse);
                        result.UserModel = userResponse;
                        result.UserModel.ConfirmPassword = result.UserModel.Password;

                        #region User Type Term List
                        var projectTermApiResult = _projectTermController.GetProjectTermByCategoryName(null).Data as List<ProjectTermResultVM>;
                        result.UserTypeTermList = projectTermApiResult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.UserType)).ToList();
                        #endregion User Type Term List

                        #region Property List
                        var propertyAPIResult = _propertyController.GetPropertyList();
                        if (propertyAPIResult.Success && propertyAPIResult.Data != null)
                        {
                            result.PropertyList = propertyAPIResult.Data as List<PropertyResultVM>;
                        }
                        #endregion Property List

                        #region Role List
                        var roleApiresult = _roleController.GetRoleListData(input.CompanyID, null, result.UserModel.UserType_Term, null, input.Token);
                        if (roleApiresult.Success && roleApiresult.Data != null)
                        {
                            result.RoleList = roleApiresult.Data as List<RoleModel>;
                        }
                        #endregion Role List

                        #region  Get User Role
                        var userRoleResult = _userRoleController.GetUserRoleByID(input.CompanyID, null, input.UserID, null, null, input.Token);
                        if (userRoleResult.Success)
                        {
                            var userRoleModelResult = userRoleResult.Data as List<UserRoleResultVM>;
                            result.AssignPropertyWithRole.UserRoleList = userRoleModelResult.ConvertAll(x => new UserRoleModel
                            {
                                RoleID = x.RoleID,
                                UserRoleID = x.UserRoleID,
                                AccessRightID = x.AccessRightID,
                                AssignBy = x.AssignBy,
                                CompanyID = x.CompanyID,
                                IsActive = x.IsActive,
                                IsSynch = x.IsSynch,
                                SynchOn = x.SynchOn,
                                UserID = x.UserID,
                                UpdateLog = x.UpdateLog,
                                PropertyName = x.PropertyName,
                                AssignOn = x.AssignOn,
                                PropertyID = x.PropertyID
                            });


                            if (result.AssignPropertyWithRole.UserRoleList != null)
                            {
                                List<string> lst = new List<string>();
                                foreach (var userRoleItem in result.AssignPropertyWithRole.UserRoleList)
                                {
                                    if (!string.IsNullOrEmpty(userRoleItem.PropertyID))
                                    {
                                        lst.Add(userRoleItem.PropertyID);
                                    }
                                }
                                result.PropertyIDs = lst.ToArray();
                            }
                        }
                        #endregion

                        return View(result);
                    }
                    else
                    {
                        apiresult.Data = result;
                        TempData["Message"] = apiresult.Message;
                        return View(result);
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, apiresult);
            }

        }

        public IActionResult EditUser(string companyID, string userID)
        {
            SearchUserVM input = new SearchUserVM();
            input.CompanyID = companyID;
            input.UserID = userID;
            input.PageNum = 1;
            input.PageSize = 500;
            return View(input);
        }

        public PartialViewResult GetUserByID(SearchUserVM input)
        {
            UserViewModel result = new UserViewModel();
            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = Constants.ErrorMessage.InvalidUserObjectSentClient;
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserByID);
                    var userJsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, userJsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), input.Token);
                    var userResponse = new UserModel();
                    if (apiresult.Success)
                    {
                        userResponse = JsonConvert.DeserializeObject<UserModel>(apiresult.Data.ToString());
                        userResponse.jsonOldData = JsonConvert.SerializeObject(userResponse);
                        result.UserModel = userResponse;
                        result.UserModel.ConfirmPassword = result.UserModel.Password;

                        #region User Type Term List
                        var projectTermApiResult = _projectTermController.GetProjectTermByCategoryName(null, input.Token).Data as List<ProjectTermResultVM>;
                        result.UserTypeTermList = projectTermApiResult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.UserType)).ToList();
                        #endregion User Type Term List

                        #region Property List
                        var propertyAPIResult = _propertyController.GetPropertyList();
                        if (propertyAPIResult.Success && propertyAPIResult.Data != null)
                        {
                            result.PropertyList = propertyAPIResult.Data as List<PropertyResultVM>;
                        }
                        #endregion Property List

                        #region Role List
                        var roleApiresult = _roleController.GetRoleListData(input.CompanyID, null, null, null, input.Token);
                        if (roleApiresult.Success && roleApiresult.Data != null)
                        {
                            result.RoleList = roleApiresult.Data as List<RoleModel>;
                        }
                        #endregion Role List

                        #region  Get User Role
                        var userRoleResult = _userRoleController.GetUserRoleByID(input.CompanyID, null, input.UserID, null, null, input.Token);
                        if (userRoleResult.Success)
                        {
                            var userRoleModelResult = userRoleResult.Data as List<UserRoleResultVM>;
                            result.AssignPropertyWithRole.UserRoleList = userRoleModelResult.ConvertAll(x => new UserRoleModel
                            {
                                RoleID = x.RoleID,
                                UserRoleID = x.UserRoleID,
                                AccessRightID = x.AccessRightID,
                                AssignBy = x.AssignBy,
                                CompanyID = x.CompanyID,
                                IsActive = x.IsActive,
                                IsSynch = x.IsSynch,
                                SynchOn = x.SynchOn,
                                UserID = x.UserID,
                                UpdateLog = x.UpdateLog,
                                PropertyName = x.PropertyName,
                                AssignOn = x.AssignOn,
                                PropertyID = x.PropertyID
                            });


                            //if (result.AssignPropertyWithRole.UserRoleList != null)
                            //{
                            //    List<string> lst = new List<string>();
                            //    foreach (var userRoleItem in result.AssignPropertyWithRole.UserRoleList)
                            //    {
                            //        if (!string.IsNullOrEmpty(userRoleItem.PropertyID))
                            //        {
                            //            lst.Add(userRoleItem.PropertyID);
                            //        }
                            //    }
                            //    result.PropertyIDs = lst.ToArray();
                            //}
                        }
                        #endregion

                    }
                    else
                    {
                        apiresult.Data = result;
                        TempData["ErrorMessage"] = apiresult.Message;

                    }
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = apiresult.Message;
            }
            return PartialView("_GetUserByID", result);
        }

        public ApiResult GetUserDetailByID(string companyID, string propertyID, string userID, string associationID, string associationTypeTerm)
        {
            SearchUserVM input = new SearchUserVM();
            input.CompanyID = companyID;
            input.UserID = userID;
            input.AssociationID = associationID;
            input.AssociationType_Term = associationTypeTerm;
            input.PageNum = 1;
            input.PageSize = 1;
            ApiResult apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    if (apiresult.Data != null)
                    {
                        apiresult.Data = JsonConvert.DeserializeObject<UserModel>(apiresult.Data.ToString());
                    }
                    apiresult.Success = true;
                }
                return apiresult;
            }
            catch (Exception ex)
            {
                apiresult.Message = ex.Message;
                return apiresult;
            }
        }


        [HttpPost]
        public PartialViewResult RolWithPropertySetup(PropertyRole model)
        {
            UserViewModel userModel = new UserViewModel();
            userModel.PropertyIDs = model.PropertyIDs.ToArray();
            userModel.DeletededProperty = model.DeletededProperty.ToList();
            if (model != null)
            {
                if (string.IsNullOrEmpty(model.PropertyRoleListJSON))
                {
                    userModel.AssignPropertyWithRole.UserRoleList = JsonConvert.DeserializeObject<List<UserRoleModel>>(model.UserListJSON.ToString());
                }
                else
                {
                    userModel.AssignPropertyWithRole.UserRoleList = JsonConvert.DeserializeObject<List<UserRoleModel>>(model.PropertyRoleListJSON.ToString());
                }
                if (userModel.PropertyIDs != null)
                {
                    if (!string.IsNullOrEmpty(model.PropertyListJSON))
                    {
                        string jsonstring = model.PropertyListJSON.Replace(@"\", string.Empty);
                        string final = jsonstring.Trim().Substring(1, (jsonstring.Length) - 2);
                        userModel.PropertyList = JsonConvert.DeserializeObject<List<PropertyResultVM>>(final.ToString());

                    }

                    if (model.RoleTypeTerm != "Company Admin")
                    {
                        foreach (var propertyID in userModel.PropertyIDs)
                        {
                            var selectedUserRoleItem = userModel.AssignPropertyWithRole.UserRoleList.FirstOrDefault(c => c.PropertyID == propertyID && c.RoleID == model.RoleID && !string.IsNullOrEmpty(c.UserRoleID));
                            if (selectedUserRoleItem == null)
                            {
                                UserRoleModel obj = new UserRoleModel();
                                obj.PropertyID = propertyID;
                                obj.RoleID = model.RoleID;
                                obj.UserID = model.UserID;
                                obj.CompanyID = model.CompanyID;
                                obj.AssignBy = model.AssignBy;
                                obj.IsActive = true;
                                obj.IsDeletedUserRole = false;
                                obj.PropertyName = userModel.PropertyList.FirstOrDefault(c => c.PropertyID == obj.PropertyID).PropertyName;
                                userModel.AssignPropertyWithRole.UserRoleList.Add(obj);
                            }
                            else
                            {
                                selectedUserRoleItem.IsDeletedUserRole = false;
                            }
                        }
                    }
                    else
                    {
                        var selectedUserRoleItem = userModel.AssignPropertyWithRole.UserRoleList.FirstOrDefault(c => c.RoleID == model.RoleID && !string.IsNullOrEmpty(c.UserRoleID));
                        if (selectedUserRoleItem == null)
                        {
                            UserRoleModel obj = new UserRoleModel();
                            obj.RoleID = model.RoleID;
                            obj.UserID = model.UserID;
                            obj.CompanyID = model.CompanyID;
                            obj.AssignBy = model.AssignBy;
                            obj.IsActive = true;
                            obj.IsDeletedUserRole = false;
                            //obj.PropertyName = userModel.PropertyList.FirstOrDefault(c => c.PropertyID == obj.PropertyID).PropertyName;
                            userModel.AssignPropertyWithRole.UserRoleList.Add(obj);
                        }
                        else
                        {
                            selectedUserRoleItem.IsDeletedUserRole = false;
                        }
                    }
                    //       userModel.DeletededProperty = userModel.AssignPropertyWithRole.UserRoleList.Where(c => !string.IsNullOrEmpty(c.UserRoleID)).Select(m => m.PropertyID).ToList();



                    if (model.RowNo != null)
                    {
                        if (string.IsNullOrEmpty(userModel.AssignPropertyWithRole.UserRoleList[model.RowNo.Value].UserRoleID))
                        {
                            userModel.AssignPropertyWithRole.UserRoleList.RemoveAt(model.RowNo.Value);
                        }


                        for (var k = 0; k < userModel.AssignPropertyWithRole.UserRoleList.Count; k++)
                        {

                            if (k == model.RowNo && !string.IsNullOrEmpty(userModel.AssignPropertyWithRole.UserRoleList[k].UserRoleID))
                            {
                                userModel.AssignPropertyWithRole.UserRoleList[k].IsDeletedUserRole = true;
                            }
                            //else
                            //{
                            //    userModel.AssignPropertyWithRole.UserRoleList[k].IsDeletedUserRole = false;
                            //}

                        }
                    }
                    //userModel.AssignPropertyWithRole.UserRoleList.ForEach((ele) =>
                    //  {
                    //      if (userModel.DeletededProperty.Any(c => c == ele.PropertyID && !string.IsNullOrEmpty(ele.UserRoleID)))
                    //      {
                    //          ele.IsDeletedUserRole = true;
                    //      }
                    //      else
                    //      {
                    //          ele.IsDeletedUserRole = false;

                    //      }
                    //  });
                }

                #region Role List
                //var roleApiresult = _roleController.GetRoleListData(model.CompanyID, null, model.UserType_Term, null);          
                var roleApiresult = _roleController.GetRoleListData(model.CompanyID, null, null, null);
                if (roleApiresult.Success && roleApiresult.Data != null)
                {
                    userModel.RoleList = roleApiresult.Data as List<RoleModel>;
                }
                #endregion


                userModel.PropertyRoleListJSON = JsonConvert.SerializeObject(userModel.AssignPropertyWithRole.UserRoleList);

            }
            ModelState.Clear();
            return PartialView("_RoleWithPropertySetup", userModel);
        }

        public IActionResult UserProfile()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string UserId = allCookie["UserId"];
            UserProfileModel userProfile = new UserProfileModel();
            ApiResult apiresult = new ApiResult();
            ApiResult empresult = new ApiResult();

            SearchUserVM input = new SearchUserVM();
            input.CompanyID = companyID;
            input.UserID = UserId;
            input.PageNum = 1;
            input.PageSize = 1;

            var url = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserByID);
            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                if (apiresult.Data != null)
                {
                    userProfile = JsonConvert.DeserializeObject<UserProfileModel>(apiresult.Data.ToString());
                    SearchEmployeeVM getEmployee = new SearchEmployeeVM();
                    getEmployee.UserID = userProfile.UserID;
                    getEmployee.PageNum = 1;
                    getEmployee.PageSize = 1;

                    var empUrl = clsCommon.GetEnumDescription(Enums.EmployeeAPIRequest.GetEmployeeByID);
                    var EMPData = JsonConvert.SerializeObject(getEmployee, Formatting.Indented);
                    empresult = CommonService.CallWebAPIMethod(empUrl, EMPData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                    EmployeeModel employeeDetail = JsonConvert.DeserializeObject<EmployeeModel>(empresult.Data.ToString());
                    userProfile.firstName = employeeDetail.FName;
                    userProfile.lastName = employeeDetail.LName;
                    userProfile.jsonOldData = JsonConvert.SerializeObject(userProfile);
                    userProfile.ConfirmPassword = userProfile.Password;
                }
                apiresult.Success = true;
            }

            return View(userProfile);
        }

        public JsonResult UpdatePassword(string Password, string currentPassword, string userId)
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            string UserId = allCookie["UserId"];
            StatusTermModel updatePassword = new StatusTermModel();
            ApiResult apiresult = new ApiResult();

            SearchUserVM input = new SearchUserVM();
            input.CompanyID = companyID;
            input.UserID = UserId;
            input.PageNum = 1;
            input.PageSize = 1;
            ApiResult userresult = new ApiResult();

            var userurl = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserByID);
            var userData = JsonConvert.SerializeObject(input, Formatting.Indented);
            userresult = CommonService.CallWebAPIMethod(userurl, userData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (userresult.Success)
            {
                if (userresult.Data != null)
                {
                    UserProfileModel userProfile = JsonConvert.DeserializeObject<UserProfileModel>(userresult.Data.ToString());
                    if (userProfile.Password.ToUpper() != currentPassword.ToUpper())
                    {
                        apiresult.Data = null;
                        apiresult.Message = "Current Password Does Not Match With PassWord";
                        apiresult.Success = false;
                    }
                    else
                    {
                        updatePassword.TableName = "usr_user";
                        updatePassword.Primarykey = "UserID";
                        updatePassword.PrimarykeyValue = userId;
                        updatePassword.UpdateColumnName = "Password";
                        updatePassword.UpdateColumnValue = Utilities.Encrypt(Password, Constants.EncryptionKey);

                        var url = clsCommon.GetEnumDescription(Enums.CommonAPIRequest.ChangePassword);
                        var jsonData = JsonConvert.SerializeObject(updatePassword, Formatting.Indented);
                        apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                        apiresult.Data = Utilities.Encrypt(Password, Constants.EncryptionKey);
                    }

                }
            }

            return Json(apiresult);
        }

        public PartialViewResult AccessRight()
        {
            var apiresult = new ApiResult();
            var result = new List<dynamic>();
            var propertyList = new List<PropertyResultVM>();
            try
            {
                var propertyAPIResult = _propertyController.GetPropertyList();
                if (propertyAPIResult.Success && propertyAPIResult.Data != null)
                {
                    propertyList = propertyAPIResult.Data as List<PropertyResultVM>;
                }
                ViewBag.ProtertyList = new SelectList(propertyList.Select(x => new { Value = x.PropertyID, Text = x.PropertyName }), "Value", "Text");
                var url = clsCommon.GetEnumDescription(Enums.UserAPIRequest.GetUserAccessRightList);
                apiresult = CommonService.CallWebAPIMethod(url, null, clsCommon.GetEnumDescription(Enums.MethodType.Get));
                if (apiresult.Success)
                {
                    result = JsonConvert.DeserializeObject<List<dynamic>>(apiresult.Data.ToString());
                }
                else
                {
                    apiresult.Data = result;
                    TempData["ErrorMessage"] = apiresult.Message;
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = apiresult.Message;
            }
            return PartialView("_AccessRight", result);
        }
    }
}