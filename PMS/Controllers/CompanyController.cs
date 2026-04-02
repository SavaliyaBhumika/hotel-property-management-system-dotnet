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
using static Common.Helpers.Enums;
using DBconnection.Helpers;
using Microsoft.AspNetCore.Hosting;
using PMS.Models;
using Microsoft.Extensions.Options;
using System.IO;

namespace PMS.Controllers
{
    public class CompanyController : BaseController
    {
        private AddressController _addressController;
        private DocumentController _documentController;
        private ContactController _contactController;
        private ProjectTermController _projectTermController;
        private readonly IHostingEnvironment _hostingEnvironment;
        private IOptions<AppSettingsModel> _appSetting;

        public CompanyController(IHostingEnvironment hostingEnvironment, AddressController addressController, DocumentController documentController, ContactController contactController, ProjectTermController projectTermController, IOptions<AppSettingsModel> appSetting)
        {
            _hostingEnvironment = hostingEnvironment;
            _addressController = addressController;
            _documentController = documentController;
            _contactController = contactController;
            _projectTermController = projectTermController;
            _appSetting = appSetting;
        }
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Edit()
        {
            return View();
        }

        public PartialViewResult GetCompanyByID(DefaultCompanyModel defaultInput)
        {

            var apiresult = new ApiResult();
            try
            {
                var url = clsCommon.GetEnumDescription(Enums.CompanyAPIRequest.GetCompanyById);
                string getURL = string.Format(url, defaultInput.CompanyID);
                apiresult = CommonService.CallWebAPIMethod(getURL, null, clsCommon.GetEnumDescription(Enums.MethodType.Get), defaultInput.Token);
                var response = new CompanyViewModel();
                if (apiresult.Success)
                {
                    response.company = JsonConvert.DeserializeObject<CompanyModel>(apiresult.Data.ToString());
                    response.company.jsonOldData = JsonConvert.SerializeObject(response.company);

                    if (string.IsNullOrEmpty(response.company.Thumbnail) && string.IsNullOrEmpty(response.company.CompanyLogo))
                        response.company.CompanyLogoImagePath = _appSetting.Value.DefaultCompanyImagePath;
                }
                if (apiresult.StatusCode == 401)
                {
                    ViewBag.Authorised = "UnAuthorised";
                }
                else
                {
                    ViewBag.Authorised = "";
                }
                #region Get CompanyAddress

                if (response.company != null)
                {
                    string businessDomain = clsCommon.GetEnumDescription(Enums.TermCategory.BusinessDomain);
                    string organizationType = clsCommon.GetEnumDescription(Enums.TermCategory.OrganizationType);
                    string companyDocument = clsCommon.GetEnumDescription(Enums.TermCategory.CompanyDocument);

                    string concatProjectTerm = string.Concat(businessDomain, organizationType, companyDocument);

                    var projectTermList = _projectTermController.GetProjectTermByCategoryName(concatProjectTerm, defaultInput.Token).Data as List<ProjectTermResultVM>;

                    #region Get BusinessDomain
                    var businessTypeList = projectTermList.Where(c => c.CategoryName == businessDomain).ToList() as List<ProjectTermResultVM>;
                    response.businessDomainList = businessTypeList;
                    #endregion

                    #region Get BusinessDomain
                    var organizationTypeList = projectTermList.Where(c => c.CategoryName == organizationType).ToList() as List<ProjectTermResultVM>;
                    response.organizationTypeList = organizationTypeList;
                    #endregion

                    string addressAssociationTypeTerm = clsCommon.GetEnumDescription(AssociationTypeTerm.COMPANY);
                    string registerAddressTypeTerm = clsCommon.GetEnumDescription(AddressTypeTerm.RegisterAddress);
                    string officeAddressTypeTerm = clsCommon.GetEnumDescription(AddressTypeTerm.OfficeAddress);
                    var registerAddressApiResult = _addressController.GetAddressByID(null, response.company.RegisteredAddressID, response.company.CompanyID, addressAssociationTypeTerm, registerAddressTypeTerm, defaultInput.Token);
                    var officeAddressApiResult = _addressController.GetAddressByID(null, response.company.OfficeAddressID, response.company.CompanyID, addressAssociationTypeTerm, officeAddressTypeTerm, defaultInput.Token);

                    if (registerAddressApiResult != null)
                    {
                        if (registerAddressApiResult.Success && registerAddressApiResult.Data != null)
                        {
                            response.companyAddress.Add(registerAddressApiResult.Data);
                        }
                        else
                        {
                            apiresult.Message = registerAddressApiResult.Message;
                        }
                    }
                    if (officeAddressApiResult != null)
                    {
                        if (officeAddressApiResult.Success && officeAddressApiResult.Data != null)
                        {
                            response.companyAddress.Add(officeAddressApiResult.Data);
                        }
                        else
                        {
                            apiresult.Message = officeAddressApiResult.Message;
                        }
                    }

                    #region get Project Term Document  
                    string assosiationID = response.company.CompanyID;
                    var projectTermAddressList = _addressController.GetDefaultCompanyAddress(defaultInput.CompanyID, null, defaultInput.CompanyID, addressAssociationTypeTerm) as List<AddressResultVM>;
                    #endregion

                    if (projectTermAddressList != null)
                    {
                        foreach (var item in projectTermAddressList)
                        {
                            if (!response.companyAddress.Any(c => c.AddressType_Term == item.AddressType_Term))
                            {
                                response.companyAddress.Add(item);
                            }
                        }
                    }

                    #endregion

                    #region Get Contact
                    string contactID = response.company.PrimaryContactID;
                    string associationTypeTerm = clsCommon.GetEnumDescription(AssociationTypeTerm.COMPANY);
                    var contactApiResult = _contactController.GetContactByID(defaultInput.CompanyID, null, contactID, defaultInput.CompanyID, associationTypeTerm, defaultInput.Token);
                    if (contactApiResult.Success)
                    {
                        response.companyContactDetail = contactApiResult.Data;
                    }
                    else
                    {
                        apiresult.Success = false;
                        apiresult.Message = contactApiResult.Message;
                    }

                    #endregion

                    #region get Project Term Document 
                    var projectTermDocumentList = projectTermList.Where(c => c.CategoryName == companyDocument).ToList() as List<ProjectTermResultVM>;
                    #endregion


                    #region Get Document
                    var documentApiResult = _documentController.GetDocumentByID(defaultInput.CompanyID, null, defaultInput.CompanyID, associationTypeTerm, defaultInput.Token);

                    if (documentApiResult.Success)
                    {
                        response.companyDocuments = documentApiResult.Data;

                        foreach (var item in response.companyDocuments)
                        {
                            item.Icon = CommonService.GetIconURL(item);
                        }
                        if (response.companyDocuments != null)
                        {
                            if (projectTermDocumentList != null)
                            {
                                foreach (var item in projectTermDocumentList)
                                {
                                    string docAssociationTypeTerm = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.COMPANY);

                                    if (!response.companyDocuments.Any(c => c.DocumentTitle == item.TermName))
                                    {
                                        DocumentModel documentItem = new DocumentModel();
                                        documentItem.AssociattionID = defaultInput.CompanyID;
                                        documentItem.AssociationType_Term = docAssociationTypeTerm;
                                        documentItem.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                                        documentItem.CompanyID = defaultInput.CompanyID;
                                        documentItem.DocumentTitle = item.TermName;
                                        response.companyDocuments.Add(documentItem);
                                    }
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
            catch (Exception ex)
            {
                apiresult.Success = false;
                apiresult.Message = ex.Message;
            }
            if (!apiresult.Success)
            {
                TempData["ErrorMessage"] = apiresult.Message;
            }
            ViewBag.FileExtension = Constants.DocumentExtension;
            return PartialView("_GetCompanyByID", apiresult.Data);
        }

    }
}