using System;
using System.Collections.Generic;
using System.IO;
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
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using PMS.Helper;
using static Common.Helpers.Enums;

namespace PMS.Controllers
{
    public class EmployeeController : BaseController
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private ProjectTermController _projectTermController;
        private DepartmentController _departmentController;
        private RoleController _roleController;
        private AddressController _addressController;
        private DocumentController _documentController;
        private UserController _userController;
        private IOptions<AppSettingsModel> _appSetting;

        public EmployeeController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, ProjectTermController projectTermController, DepartmentController departmentController, RoleController roleController, AddressController addressController, DocumentController documentController, UserController userController, IOptions<AppSettingsModel> appSetting)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _projectTermController = projectTermController;
            _departmentController = departmentController;
            _roleController = roleController;
            _addressController = addressController;
            _documentController = documentController;
            _userController = userController;
            _appSetting = appSetting;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddEmployee()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];

            EmployeeViewModel inputModel = new EmployeeViewModel();

            string EmployeeDesignation = clsCommon.GetEnumDescription(Enums.TermCategory.EmployeeDesignation);
            string EmployementType = clsCommon.GetEnumDescription(Enums.TermCategory.EmployementType);
            string UserType = clsCommon.GetEnumDescription(Enums.TermCategory.UserType);
            string EmployeeDocument = clsCommon.GetEnumDescription(Enums.TermCategory.EmployeeDocument);
            string concatProjectTerm = string.Concat(EmployeeDesignation, EmployementType, UserType, EmployeeDocument);

            var projectTermResult = _projectTermController.GetProjectTermByCategoryName(concatProjectTerm).Data as List<ProjectTermResultVM>;

            if (projectTermResult != null)
            {
                inputModel.designationList = projectTermResult.Where(c => c.CategoryName == EmployeeDesignation).ToList();
                inputModel.employmentTypeList = projectTermResult.Where(c => c.CategoryName == EmployementType).ToList();
                inputModel.userTypeList = projectTermResult.Where(c => c.CategoryName == UserType).ToList();

                var projectTermDocumentList = projectTermResult.Where(c => c.CategoryName == EmployeeDocument).ToList();

                if (projectTermDocumentList != null)
                {
                    string statusTerm = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                    foreach (var item in projectTermDocumentList)
                    {
                        string docAssociationTypeTerm = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);

                        if (!inputModel.employeeDocuments.Any(c => c.DocumentTitle == item.TermName))
                        {
                            DocumentModel documentItem = new DocumentModel();
                            documentItem.AssociattionID = companyID;
                            documentItem.AssociationType_Term = docAssociationTypeTerm;
                            documentItem.Status_Term = statusTerm;
                            documentItem.CompanyID = companyID;
                            documentItem.DocumentTitle = item.TermName;
                            inputModel.employeeDocuments.Add(documentItem);
                        }
                    }
                }
            }
            // start department list dropdown bind  
            inputModel.departmentList = _departmentController.DepartmentDDL(companyID);
            // start department list dropdown bind  
            inputModel.employee.CompanyID = companyID;
            inputModel.userModel.CompanyID = companyID;
            inputModel.employee.ProfilePicFullPath = _appSetting.Value.DefaultUserPath;
            return View(inputModel);
        }


        public PartialViewResult EmaployeeList(DefaultCompanyModel input)
        {
            SearchEmployeeVM model = new SearchEmployeeVM();
            model.CompanyID = input.CompanyID;
            model.PageNum = 1;
            model.PageSize = 500;
            var apiresult = new ApiResult();
            var response = new List<EmployeeModel>();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.EmployeeAPIRequest.GetEmployeeList);
                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), input.Token);

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<EmployeeModel>>(apiresult.Data.ToString());
                }
                else
                {
                    TempData["ErrorMessage"] = apiresult.Message;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return PartialView("_EmaployeeList", response);
        }

        [HttpGet]
        public ActionResult EditEmployee(string companyID, string employeeID)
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
                    SearchEmployeeVM employeeSearch = new SearchEmployeeVM();
                    employeeSearch.PageNum = 1;
                    employeeSearch.PageSize = 1;
                    employeeSearch.CompanyID = companyID;
                    employeeSearch.EmployeeID = employeeID;
                    var url = clsCommon.GetEnumDescription(Enums.EmployeeAPIRequest.GetEmployeeByID);
                    var jsonData = JsonConvert.SerializeObject(employeeSearch, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                    var response = new EmployeeViewModel();
                    if (apiresult.Success)
                    {
                        response.employee = JsonConvert.DeserializeObject<EmployeeModel>(apiresult.Data.ToString());
                     
                        response.employee.jsonOldData = JsonConvert.SerializeObject(response.employee);
                        if (string.IsNullOrEmpty(response.employee.ProfilePic))
                        {
                            response.employee.ProfilePicFullPath = _appSetting.Value.DefaultUserPath;
                        }
                        //********************************//
                        string EmployeeDesignation = clsCommon.GetEnumDescription(Enums.TermCategory.EmployeeDesignation);
                        string EmployementType = clsCommon.GetEnumDescription(Enums.TermCategory.EmployementType);
                        string UserType = clsCommon.GetEnumDescription(Enums.TermCategory.UserType);
                        string EmployeeDocument = clsCommon.GetEnumDescription(Enums.TermCategory.EmployeeDocument);
                        string concatProjectTerm = string.Concat(EmployeeDesignation, EmployementType, UserType, EmployeeDocument);

                        var projectTermApiResult = _projectTermController.GetProjectTermByCategoryName(concatProjectTerm).Data as List<ProjectTermResultVM>;

                        response.userTypeList = projectTermApiResult.Where(c => c.CategoryName == UserType).ToList();
                        response.designationList = projectTermApiResult.Where(c => c.CategoryName == EmployeeDesignation).ToList();
                        response.employmentTypeList = projectTermApiResult.Where(c => c.CategoryName == EmployementType).ToList();

                        response.departmentList = _departmentController.DepartmentDDL(companyID);


                        #region Get EmployeeAddress

                        if (response.employee != null)
                        {
                            string associationTypeTerm = clsCommon.GetEnumDescription(AssociationTypeTerm.EMPLOYEE);
                            string statusTerm = clsCommon.GetEnumDescription(StatusTerm.Active);

                            #region Get EmployeeAddress

                            if (response.employee.PresentAddressID != null)
                            {
                                string addressTypeTerm = clsCommon.GetEnumDescription(AddressTypeTerm.OfficeAddress);
                                var addressApiResult = _addressController.GetAddressByID(null, response.employee.PresentAddressID, response.employee.EmployeeID, associationTypeTerm, addressTypeTerm);
                                if (addressApiResult.Success)
                                {
                                    if (addressApiResult.Data != null)
                                    {
                                        response.employeeAddress = addressApiResult.Data;
                                        response.employeeAddress.CompanyID = response.employee.CompanyID;
                                        response.employeeAddress.AssociationID = response.employee.EmployeeID;
                                    }
                                    else
                                    {
                                        response.employeeAddress.CompanyID = response.employee.CompanyID;
                                        response.employeeAddress.AssociationID = response.employee.EmployeeID;
                                        response.employeeAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.OfficeAddress);
                                        response.employeeAddress.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);
                                    }
                                    if (!string.IsNullOrEmpty(response.employee.PermenantAddressID))
                                    {
                                        response.employeeAddress.IsSamePermanentAddress = true;
                                    }
                                }
                                else
                                {
                                    apiresult.Message = addressApiResult.Message;
                                }
                            }

                            #endregion

                            #endregion

                            #region Get User
                            if (response.employee.IsSystemUser && !string.IsNullOrEmpty(response.employee.UserID))
                            {
                                string userID = response.employee.UserID;

                                var userApiResult = _userController.GetUserDetailByID(companyID, null, userID, response.employee.EmployeeID, associationTypeTerm);
                                if (userApiResult.Success)
                                {
                                    if (userApiResult.Data != null)
                                    {
                                        var userModel = userApiResult.Data as UserModel;
                                        response.userModel.UserID = userModel.UserID;
                                        response.userModel.UpdateLog = userModel.UpdateLog;
                                        response.userModel.UserType_Term = userModel.UserType_Term;
                                        response.userModel.Status_Term = userModel.Status_Term;
                                        response.userModel.ProfileImage = userModel.ProfileImage;
                                        response.userModel.Password = userModel.Password;
                                        response.userModel.ConfirmPassword = userModel.Password;
                                        response.userModel.MobileNo = userModel.MobileNo;
                                        response.userModel.jsonOldData = userModel.jsonOldData;
                                        response.userModel.IsSynch = userModel.IsSynch;
                                        response.userModel.IsDefault = userModel.IsDefault;
                                        response.userModel.IsActive = userModel.IsActive;
                                        response.userModel.EMail = userModel.EMail;
                                        response.userModel.DisplayUserName = userModel.DisplayUserName;
                                        response.userModel.DefaultPropertyID = userModel.DefaultPropertyID;
                                        response.userModel.CreatedBy = userModel.CreatedBy;
                                        response.userModel.CreatedOn = userModel.CreatedOn;
                                        response.userModel.CompanyID = userModel.CompanyID;
                                        response.userModel.AssociationType_Term = userModel.AssociationType_Term;
                                        response.userModel.AssociationID = userModel.AssociationID;
                                        response.userModel.ConfirmPassword = response.userModel.Password;
                                    }
                                }
                                else
                                {
                                    apiresult.Success = false;
                                    TempData["ErrorMesssage"] = userApiResult.Message;
                                }
                            }
                            #endregion

                            #region get Project Term Document 
                            var projectTermDocumentList = projectTermApiResult.Where(c => c.CategoryName == EmployeeDocument).ToList();
                            #endregion


                            #region Get Document
                            var documentApiResult = _documentController.GetDocumentByID(companyID, null, response.employee.EmployeeID, associationTypeTerm);

                            if (documentApiResult.Success)
                            {
                                response.employeeDocuments = documentApiResult.Data;
                                if (response.employeeDocuments != null)
                                {
                                    foreach (var item in response.employeeDocuments)
                                    {
                                        item.Icon = CommonService.GetIconURL(item);
                                    }
                                    //if any document is not uploaded then add 
                                    foreach (var item in projectTermDocumentList)
                                    {
                                        string docAssociationTypeTerm = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);

                                        if (!response.employeeDocuments.Any(c => c.DocumentTitle == item.TermName))
                                        {
                                            DocumentModel documentItem = new DocumentModel();
                                            documentItem.AssociattionID = response.employee.EmployeeID;
                                            documentItem.AssociationType_Term = docAssociationTypeTerm;
                                            documentItem.Status_Term = statusTerm;
                                            documentItem.CompanyID = companyID;
                                            documentItem.DocumentTitle = item.TermName;
                                            response.employeeDocuments.Add(documentItem);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                apiresult.Success = false;
                                apiresult.Message = documentApiResult.Message;
                            }

                            #endregion

                            apiresult.Data = response;
                            apiresult.Success = true;
                            apiresult.Message = "Record Fetch Successfully";
                            ViewBag.apiresult = JsonConvert.SerializeObject(apiresult);
                        }
                    }
                    else
                    {
                        apiresult.Data = response;
                        ViewBag.apiresult = JsonConvert.SerializeObject(apiresult);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMesssage"] = ex.Message;
            }
            ViewBag.FileExtension = Constants.DocumentExtension;
            return View(apiresult.Data);
        }

    }
}