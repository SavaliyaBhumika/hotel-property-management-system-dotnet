using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DBconnection.Model;
using Microsoft.AspNetCore.Mvc;
using Common.Helpers;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using PMS.Helper;
using System.IO;
using static Common.Helpers.Enums;
using DBconnection.Helpers;
using Microsoft.AspNetCore.Hosting;
using PMS.Models;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace PMS.Controllers
{
    public class PropertyController : BaseController
    {
        public static IHttpContextAccessor _httpContextAccessor;
        private AddressController _addressController;
        private DocumentController _documentController;
        private ContactController _contactController;
        private ProjectTermController _projectTermController;
        private readonly IHostingEnvironment _hostingEnvironment;
        private IOptions<AppSettingsModel> _appSetting;

        public PropertyController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, AddressController addressController, DocumentController documentController, ContactController contactController, ProjectTermController projectTermController, IOptions<AppSettingsModel> appSetting)
        {
            _hostingEnvironment = hostingEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _addressController = addressController;
            _documentController = documentController;
            _contactController = contactController;
            _projectTermController = projectTermController;
            _appSetting = appSetting;
        }


        public IActionResult Index()
        {
            //HttpContext.Session.removePropertyId();
            //HttpContext.Session.removePropertyName();
            return View();
        }

        public PartialViewResult PropertyList(string token)
        {
            SearchPropertyModel model = new SearchPropertyModel();
            model.PageNum = 1;
            model.PageSize = 50;
            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Message"] = Constants.ErrorMessage.InvalidUserObjectSentClient;
                    return PartialView("_PropertyList", apiresult.Data);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.PropertAPIRequest.GetPropertyList);
                    var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                    var response = new List<PropertyResultVM>();
                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<List<PropertyResultVM>>(apiresult.Data.ToString());
                        apiresult.Data = response;

                        return PartialView("_PropertyList", apiresult.Data);
                    }
                    else
                    {
                        apiresult.Data = response;
                        TempData["Message"] = apiresult.Message;
                        return PartialView("_PropertyList", apiresult.Data);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                return PartialView("_PropertyList", apiresult.Data);
            }
        }

        public IActionResult AddProperty()
        { 
            return View();
        }

        public PartialViewResult AddNewProperty(DefaultCompanyModel defaultInput)
        {
            PropertyViewModel input = new PropertyViewModel();
            input.propertyContactDetail.CompanyID = defaultInput.CompanyID;
            input.proprtyModel.CompanyID = defaultInput.CompanyID;
            input.propertyAddress.CompanyID = defaultInput.CompanyID; 
            input.proprtyModel.PropertyLogoPath = _appSetting.Value.DefaultPropertyImagePath;

            #region get Project Term Document  
             
            string propertyDocument = clsCommon.GetEnumDescription(Enums.TermCategory.PropertyDocument); 
            string concatProjectTerm = string.Concat( propertyDocument);


            var projectTermDocumentList = _projectTermController.GetProjectTermByCategoryName(concatProjectTerm, defaultInput.Token).Data as List<ProjectTermResultVM>;
            //if any document is not uploaded then add 
            if (projectTermDocumentList != null)
            {
                foreach (var item in projectTermDocumentList)
                {
                    string docAssociationTypeTerm = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY);

                    DocumentModel documentItem = new DocumentModel();
                    documentItem.AssociationType_Term = docAssociationTypeTerm;
                    documentItem.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                    documentItem.CompanyID = defaultInput.CompanyID;
                    documentItem.DocumentTitle = item.TermName;
                    input.propertyDocuments.Add(documentItem);
                }
            }
            #endregion
            input.proprtyModel.PropertyLogoPath = _appSetting.Value.DefaultPropertyImagePath;
            return PartialView("_AddNewProperty", input);
        }
         
        public IActionResult EditProperty(string companyID, string propertyID)
        {
            DefaultCompanyModel input = new DefaultCompanyModel();
            input.CompanyID = companyID;
            input.PropertyID = propertyID;
            return View(input);

        }

        public PartialViewResult GetPropertyByID(DefaultCompanyModel input)
        {
            SearchPropertyModel model = new SearchPropertyModel();
            model.CompanyID = input.CompanyID;
            model.PropertyID = input.PropertyID;
            model.PageNum = 1;
            model.PageSize = 1;
            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = (Constants.ErrorMessage.InvalidUserObjectSentClient);
                    return View("_GetPropertyByID", apiresult.Data);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.PropertAPIRequest.GetPropertyByID);

                    var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post), input.Token);
                  
                    var response = new PropertyViewModel();
                    if (apiresult.Success)
                    {
                        response.proprtyModel = JsonConvert.DeserializeObject<PropertyModel>(apiresult.Data.ToString());
                        response.proprtyModel.jsonOldData = JsonConvert.SerializeObject(response.proprtyModel);

                        if (string.IsNullOrEmpty(response.proprtyModel.Thumbnail) && string.IsNullOrEmpty(response.proprtyModel.Logo))
                        {
                            response.proprtyModel.PropertyLogoPath = _appSetting.Value.DefaultPropertyImagePath;
                        }

                        //if (response.proprtyModel != null && !string.IsNullOrEmpty(response.proprtyModel.Logo))
                        //{
                        //    string propertyPath = Path.Combine("Upload", response.proprtyModel.CompanyID, "Property", response.proprtyModel.PropertyID, "thumb");
                        //    response.proprtyModel.PropertyLogoPath = Path.Combine(_appSetting.Value.APIURL, propertyPath, response.proprtyModel.Logo);
                        //}
                        //else
                        //{
                        //    response.proprtyModel.PropertyLogoPath = _appSetting.Value.DefaultPropertyImagePath;
                        //}

                        #region Get PropertyAddress

                        if (response.proprtyModel.AddressID != null)
                        {
                            string addressAssociationTypeTerm = clsCommon.GetEnumDescription(AssociationTypeTerm.PROPERTY);
                            string addressTypeTerm = clsCommon.GetEnumDescription(AddressTypeTerm.OfficeAddress);
                            var addressApiResult = _addressController.GetAddressByID(response.proprtyModel.PropertyID, response.proprtyModel.AddressID, response.proprtyModel.PropertyID, addressAssociationTypeTerm, addressTypeTerm, input.Token);
                            if (addressApiResult.Success)
                            {
                                if (addressApiResult.Data != null)
                                {
                                    response.propertyAddress = addressApiResult.Data;
                                    response.propertyAddress.CompanyID = response.proprtyModel.CompanyID;
                                    response.propertyAddress.PropertyID = response.proprtyModel.PropertyID;
                                    response.propertyAddress.AssociationID = response.proprtyModel.PropertyID;
                                }
                                else
                                {
                                    response.propertyAddress.CompanyID = response.proprtyModel.CompanyID;
                                    response.propertyAddress.PropertyID = response.proprtyModel.PropertyID;
                                    response.propertyAddress.AssociationID = response.proprtyModel.PropertyID;
                                    response.propertyAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.OfficeAddress);
                                    response.propertyAddress.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY);
                                }
                            }
                            else
                            {
                                apiresult.Message = addressApiResult.Message;
                            }
                        }

                        #endregion

                        #region Get Contact
                        string contactID = response.proprtyModel.PrimaryContactID;
                        string associationTypeTerm = clsCommon.GetEnumDescription(AssociationTypeTerm.PROPERTY);
                        var contactApiResult = _contactController.GetContactByID(input.CompanyID, input.PropertyID, contactID, input.PropertyID, associationTypeTerm, input.Token);
                        if (contactApiResult.Success)
                        {
                            if (contactApiResult.Data != null)
                            {
                                response.propertyContactDetail = contactApiResult.Data;
                            }
                            else
                            {
                                response.propertyContactDetail.AssociationID = response.proprtyModel.PropertyID;
                                response.propertyContactDetail.AssociationType_Tern = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY);
                                response.propertyContactDetail.CompanyID = response.proprtyModel.CompanyID;
                                response.propertyContactDetail.PropertyID = response.proprtyModel.PropertyID;
                                response.propertyContactDetail.CreatedBy = response.proprtyModel.CreatedBy;
                                response.propertyContactDetail.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                            }
                        }
                        else
                        {
                            apiresult.Success = false;
                            apiresult.Message = contactApiResult.Message;
                        }

                        #endregion

                        #region get Project Term Document 
                        var projectTermDocumentList = _projectTermController.GetProjectTermByCategoryName(clsCommon.GetEnumDescription(Enums.TermCategory.PropertyDocument), input.Token).Data as List<ProjectTermResultVM>;
                        #endregion

                        #region Get Document
                        var documentApiResult = _documentController.GetDocumentByID(input.CompanyID, input.PropertyID, input.PropertyID, associationTypeTerm, input.Token);

                        if (documentApiResult.Success)
                        {
                            response.propertyDocuments = documentApiResult.Data;
                          

                            if (response.propertyDocuments != null)
                            {
                                foreach (var item in response.propertyDocuments)
                                {
                                    item.Icon = CommonService.GetIconURL(item);
                                }
                                //if any document is not uploaded then add 
                                foreach (var item in projectTermDocumentList)
                                {
                                    string docAssociationTypeTerm = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY);

                                    if (!response.propertyDocuments.Any(c => c.DocumentTitle == item.TermName))
                                    {
                                        DocumentModel documentItem = new DocumentModel();
                                        documentItem.AssociattionID = input.PropertyID;
                                        documentItem.AssociationType_Term = docAssociationTypeTerm;
                                        documentItem.Status_Term = "ACTIVE";
                                        documentItem.CompanyID = input.CompanyID;
                                        documentItem.PropertyID = input.PropertyID;
                                        documentItem.DocumentTitle = item.TermName;
                                        response.propertyDocuments.Add(documentItem);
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
                    else
                    {
                        apiresult.Data = response;
                        ViewBag.apiresult = JsonConvert.SerializeObject(apiresult); 
                    }
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = StatusCodes.Status500InternalServerError;
            }
            ViewBag.FileExtension = Constants.DocumentExtension;
            return PartialView("_GetPropertyByID", apiresult.Data);
        }


        [HttpPost]
        public IActionResult UpdateProperty([FromForm] PropertyViewModel input)
        {
            SearchPropertyModel model = new SearchPropertyModel();

            var apiresult = new ApiResult();
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(Constants.ErrorMessage.InvalidUserObjectSentClient);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.PropertAPIRequest.UpdateProperty);
                    var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    List<string> fileNames = new List<string>();
                    if (input.proprtyModel.LogoImageFile != null)
                    {
                        FileInfo fileInfo = new FileInfo(input.proprtyModel.LogoImageFile.FileName);
                        fileNames.Add(fileInfo.Name);
                    }

                    apiresult = CommonService.FormDataPost(url, input.proprtyModel, clsCommon.GetEnumDescription(Enums.MethodType.Post), fileNames);
                    var response = new PropertyResultVM();
                    if (apiresult.Success)
                    {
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

        public ApiResult GetPropertyList()
        {
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            string companyID = allCookie["CompanyID"];
            SearchPropertyModel model = new SearchPropertyModel();
            model.CompanyID = companyID;
            model.PageNum = 1;
            model.PageSize = 50;
            var apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.PropertAPIRequest.GetPropertyList);

                var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var response = new List<PropertyResultVM>();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<PropertyResultVM>>(apiresult.Data.ToString());
                    apiresult.Data = response;
                    return apiresult;
                }
                else
                {
                    apiresult.Data = response;
                    return apiresult;
                }
            }
            catch (Exception ex)
            {
                apiresult.Message = ex.Message;
                apiresult.Success = false;
                return apiresult;
            }
        }


        public List<CustomerViewModel> ReturnCustomerlist()
        {

            List<CustomerViewModel> lst = new List<CustomerViewModel>();
            lst.Add(new CustomerViewModel { Name = "Sandip", Position = "developer", Age = 20, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Mahesh", Position = "developer", Age = 21, Office = "India", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Dipak", Position = "developer", Age = 22, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Dhiraj", Position = "developer", Age = 23, Office = "BJP", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Ashwin", Position = "Cricketer", Age = 20, Office = "India", Salary = 19500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Dhoni", Position = "Cricketer", Age = 25, Office = "Wipro", Salary = 22500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Sachin", Position = "Cricketer", Age = 24, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Nirav", Position = "developer", Age = 19, Office = "Mahindra", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Rahul", Position = "Cricketer", Age = 28, Office = "TCS", Salary = 18000, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Virendra", Position = "Cricketer", Age = 30, Office = "BJP", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Gautam", Position = "Cricketer", Age = 32, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Kuldip", Position = "Cricketer", Age = 34, Office = "BJP", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Dilshan", Position = "Cricketer", Age = 35, Office = "India", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Anil", Position = "Cricketer", Age = 34, Office = "Mahindra", Salary = 19750, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Harbhajan", Position = "Cricketer", Age = 31, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Ramdev", Position = "developer", Age = 20, Office = "Wipro", Salary = 20000, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Amit", Position = "developer", Age = 20, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Ganguly", Position = "Cricketer", Age = 28, Office = "Mahindra", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Soniya", Position = "developer", Age = 26, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Vasim", Position = "Cricketer", Age = 20, Office = "BJP", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Jitendra", Position = "developer", Age = 20, Office = "Mahindra", Salary = 25000, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Mickle", Position = "Cricketer", Age = 30, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Shubham", Position = "developer", Age = 31, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Virat", Position = "developer", Age = 31, Office = "Wipro", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Kamlesh", Position = "developer", Age = 27, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Hiten", Position = "developer", Age = 29, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Rudra", Position = "Politician", Age = 26, Office = "BJP", Salary = 21000, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Chirag", Position = "Politician", Age = 24, Office = "Mahindra", Salary = 25000, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Dipak", Position = "Politician", Age = 25, Office = "TCS", Salary = 18500, StartDate = new DateTime() });
            lst.Add(new CustomerViewModel { Name = "Virat", Position = "Cricketer", Age = 24, Office = "BJP", Salary = 28000, StartDate = new DateTime() });
            return lst;
        }

        public JsonResult DeleteCustomer(int id)
        {
            var jsonData = new { draw = "success" };
            return Json(jsonData);
        }

        public ApiResult GetDocumentAddressByID(string propertyID, string companyID)
        {
            SearchDocumentVM input = new SearchDocumentVM();
            input.PropertyID = propertyID;
            input.CompanyID = companyID;
            input.PageNum = 1;
            input.PageSize = 1;


            ApiResult apiresult = new ApiResult();
            SearchAddressVM propertyAddress = new SearchAddressVM();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.DocumentAPIRequest.GetDocumentByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                var response = new PropertyResultVM();
                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<List<DocumentResultVM>>(apiresult.Data.ToString());
                    apiresult.Data = response;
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


        public IActionResult SelectProperty(string token)
        {
            //HttpContext.Session.removePropertyId();
            //HttpContext.Session.removePropertyName();
            Response.Cookies.Append("PropertyID", "");
            Response.Cookies.Append("PropertyName", "");
            var allCookie = _httpContextAccessor.HttpContext.Request.Cookies;
            

            SearchRightsVM model = new SearchRightsVM();
            model.PageNum = 1;
            model.PageSize = 50;
            var apiresult = new ApiResult();
            string UserID = allCookie["UserId"];
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Message"] = Constants.ErrorMessage.InvalidUserObjectSentClient;
                    return View(apiresult.Data);
                }
                else
                {
                    var url = clsCommon.GetEnumDescription(Enums.RightsAPIRequest.GetPropertyrightList);
                    String GetConfigURL = string.Format(url, UserID);
                    //var jsonData = JsonConvert.SerializeObject(model, Formatting.Indented);
                    apiresult = CommonService.CallWebAPIMethod(GetConfigURL, null, clsCommon.GetEnumDescription(Enums.MethodType.Post), token);
                    var response = new List<PropertyResultVM>();
                    if (apiresult.Success)
                    {
                        response = JsonConvert.DeserializeObject<List<PropertyResultVM>>(apiresult.Data.ToString());
                        apiresult.Data = response;

                        //return PartialView("_PropertyList", apiresult.Data);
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
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                return View(apiresult.Data);
            }
        }
    }
}