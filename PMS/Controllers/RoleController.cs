using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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
    public class RoleController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private ProjectTermController _projectTermController;
        private RightsController _rightsController;

        public RoleController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, ProjectTermController projectTermController, RightsController rightsController)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _projectTermController = projectTermController;
            _rightsController = rightsController;
        }
        public IActionResult Index()
        {
            //string companyID = _httpContextAccessor.HttpContext.Session.getCompanyID();
            //var apiresult = new ApiResult();
            //var response = new List<RoleModel>();
            //try
            //{
            //    apiresult = GetRoleList(companyID, null, null, null);
            //    if (apiresult.Success)
            //    {
            //        response = apiresult.Data as List<RoleModel>;
            //        return View(response);
            //    }
            //    else
            //    {
            //        apiresult.Data = response;
            //        TempData["Message"] = apiresult.Message;
            //        return View(response);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    TempData["Message"] = ex.Message;
            //    return View(response);
            //}
            return View();
        }

        public PartialViewResult GetRoleList(SearchRoleVM input)
        { 
            var apiresult = new ApiResult();
            var response = new List<RoleModel>();
            try
            {
                apiresult = GetRoleListData(input.CompanyID, null, null, null, input.Token);
                if (apiresult.Success)
                {
                    response = apiresult.Data as List<RoleModel>; 
                }
                else
                {
                    apiresult.Data = response;
                    TempData["ErrorMessage"] = apiresult.Message; 
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message; 
            }
            return PartialView("_GetRoleList", response);
        }

        public ApiResult GetRoleListData(string companyID, string roleID, string userTypeTerm, string roleTypeTerm, string token=null)
        {
            SearchRoleVM model = new SearchRoleVM();
            model.CompanyID = companyID;
            model.PageNum = 1;
            model.PageSize = 100;
            model.RoleID = roleID;
            model.RoleType_Term = roleTypeTerm;
            model.UserType_Term = userTypeTerm;
            var roleList = new List<RoleModel>();
            var apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.RoleAPIRequest.GetRoleList);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    apiresult.Data = JsonConvert.DeserializeObject<List<RoleModel>>(apiresult.Data.ToString());

                }
                return apiresult;
            }
            catch (Exception ex)
            {
                apiresult.Success = false;
                apiresult.Message = ex.Message;
                apiresult.Data = new List<RoleModel>();
                return apiresult;
            }
        }

        public IActionResult AddRole()
        {
            RoleViewModel model = new RoleViewModel();
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            var apiresult = _projectTermController.GetProjectTermByCategoryName( null).Data as List<ProjectTermResultVM>;
            model.userTypeTermList = apiresult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.UserType)).ToList();
            model.roleTypeTermList = apiresult.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.ModuleName)).ToList();

            model.roleModel.CompanyID = companyID;
            return View(model);
        }

        public PartialViewResult RoleRightList(RoleViewModel model)
        {
            GroupRightModel input = new GroupRightModel();
            // RoleViewModel model = new RoleViewModel();
            var apiResult = _rightsController.GetRights(model.CompanyID, model.ModuleName_Term, null);
            if (apiResult.Success)
            {
                var rightList = apiResult.Data as List<RightsModel>;
                if (rightList != null)
                {
                    if (model.RoleRightJsonString != null)
                    {
                        var getAssignRoleRight = JsonConvert.DeserializeObject<List<RightsModel>>(model.RoleRightJsonString.ToString());
                        if (getAssignRoleRight != null)
                        {
                            foreach (var item in rightList)
                            {
                                var selectedRoleRight = getAssignRoleRight.FirstOrDefault(c => c.RightID == item.RightID);
                             
                                if (selectedRoleRight != null && !string.IsNullOrEmpty(selectedRoleRight.RoleRightID))
                                {
                                    item.RoleRightID = selectedRoleRight.RoleRightID;
                                    item.RightID = selectedRoleRight.RightID;
                                    item.RoleID = selectedRoleRight.RoleID;
                                    item.CompanyID = selectedRoleRight.CompanyID;
                                    item.IsCreate = selectedRoleRight.IsCreate;
                                    item.IsDelete = selectedRoleRight.IsDelete;
                                    item.IsUpdate = selectedRoleRight.IsUpdate;
                                    item.IsView = selectedRoleRight.IsView;
                                    item.IsExport = selectedRoleRight.IsExport;
                                }

                            }
                        }
                    }
                    model.groupRights = rightList.GroupBy(right => right.SubModuleName).OrderBy(right => right.Key).Select(r => new GroupRightModel { SubModuleName = r.Key, rightList = r.OrderBy(y => y.MenuName).ToList() }).ToList();


                    model.groupRights.ForEach((ele) =>
                    {
                        if (ele.rightList.Count > 0)
                        {
                            if (!ele.rightList.Any(c => c.IsCreate == false))
                            {
                                ele.IsCreate = true;
                            }
                            if (!ele.rightList.Any(c => c.IsView == false ))
                            {
                                ele.IsView = true;
                            }
                            if (!ele.rightList.Any(c => c.IsDelete == false))
                            {
                                ele.IsDelete = true;
                            }
                            if (!ele.rightList.Any(c => c.IsUpdate == false))
                            {
                                ele.IsUpdate = true;
                            }
                            if (!ele.rightList.Any(c => c.IsExport == false ))
                            {
                                ele.IsExport = true;
                            }
                        }

                    });
                }
            }
            GroupingRightModel rightsData = new GroupingRightModel();
            rightsData.groupRights = model.groupRights;
            return PartialView("_RoleRightList", rightsData);
        }

        public IActionResult Edit(string companyID, string roleID)
        {
            RoleViewModel model = new RoleViewModel();
            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.RoleAPIRequest.GetRoleByID);
                    SearchRoleVM searchModel = new SearchRoleVM();
                    searchModel.CompanyID = companyID;
                    searchModel.RoleID = roleID;
                    var jsonData = JsonConvert.SerializeObject(searchModel, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                    if (apiresult.Success)
                    {
                        model.roleModel = JsonConvert.DeserializeObject<RoleModel>(apiresult.Data.ToString());
                        model.roleModel.jsonOldData = JsonConvert.SerializeObject(model.roleModel);


                        string UserType = clsCommon.GetEnumDescription(Enums.TermCategory.UserType);
                        string ModuleName = clsCommon.GetEnumDescription(Enums.TermCategory.ModuleName);
                        string concatProjectTerm = string.Concat(UserType, ModuleName); 

                        var apiResultOfterm = _projectTermController.GetProjectTermByCategoryName(concatProjectTerm).Data as List<ProjectTermResultVM>;

                        model.userTypeTermList = apiResultOfterm.Where(c => c.CategoryName == UserType).ToList();
                        model.roleTypeTermList = apiResultOfterm.Where(c => c.CategoryName == ModuleName).ToList();

                        var roleRightURL = clsCommon.GetEnumDescription(Enums.RightsAPIRequest.GetAssignRoleRightsByID);
                        SearchRightsVM searchRoleRightModel = new SearchRightsVM();
                        searchRoleRightModel.CompanyID = companyID;
                        searchRoleRightModel.RoleID = roleID;
                        var roleRightJsonData = JsonConvert.SerializeObject(searchRoleRightModel, Formatting.Indented);
                        var roleRightResult = CommonService.CallWebAPIMethod(roleRightURL, roleRightJsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                        if (roleRightResult.Success)
                        {
                            model.RoleRightJsonString = JsonConvert.SerializeObject(roleRightResult.Data, Formatting.Indented);

                        }
                        else
                        {
                            apiresult.Message = roleRightResult.Message;
                            apiresult.Success = false; ;
                        }
                    }
                    else
                    {
                        TempData["ErrorMessage"] = apiresult;
                    }

                    return View(model);
                }
            }
            catch (Exception ex)
            {
                apiresult.Message = ex.Message;
                apiresult.Success = false;
                TempData["ErrorMessage"] = apiresult;
                return View(model);
            }
        }

    }
}