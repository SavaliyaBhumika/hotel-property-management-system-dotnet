using APIs.Helpers;
using APIs.Services;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Employee")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public readonly DocumentController _documentController;
        private readonly IHostingEnvironment _hostingEnvironment;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;

        public EmployeeController(IHttpContextAccessor httpContextAccessor, DocumentController documentController, IHostingEnvironment hostingEnvironment, ILoggerManager logger, IAmazonS3Service amazonS3Service, IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration)
        {
            _httpContextAccessor = httpContextAccessor;
            _documentController = documentController;
            _hostingEnvironment = hostingEnvironment;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;
        }

        #region Employee List 

        [HttpPost]
        [Route("GetEmployeeList")]
        [RoleCheck(MenuName = Constants.MenuName.EmployeeSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetEmployeeList(SearchEmployeeVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await EmployeeRepository.GetEmployeeList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<EmployeeModel>() : spResult.Data as List<EmployeeModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmployeeList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmployeeList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Employee Insert

        [HttpPost]
        [Route("InsertEmployee")]
        [RoleCheck(MenuName = Constants.MenuName.EmployeeSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertEmployee([FromForm] EmployeeModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CreatedBy))
                {
                    input.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await EmployeeRepository.InsertEmployee(input);

                if (spResult != null)
                {
                    string EmployeeID;

                    if (spResult.Success)
                    {
                        EmployeeID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(EmployeeID))
                        {
                            input.EmployeeID = EmployeeID;

                            result.Success = true;
                            result.Data = input.EmployeeID;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmployee", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmployee", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Employee Update

        [HttpPost]
        [Route("UpdateEmployee")]
        [RoleCheck(MenuName = Constants.MenuName.EmployeeSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateEmployee([FromForm] EmployeeModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.UpdatedBy))
                {
                    inputModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await EmployeeRepository.UpdateEmployee(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.EmployeeID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmployee", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmployee", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Employee Delete

        [HttpGet]
        [Route("DeleteEmployee")]
        [RoleCheck(MenuName = Constants.MenuName.EmployeeSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]

        public async Task<ActionResult<ApiResult>> DeleteEmployee(String EmployeeId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {
                var spResult = await EmployeeRepository.DeleteEmployee(EmployeeId, updateLog);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Message = Constants.EmployeeMessage.EmployeeDeleteSuccess;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteEmployee", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteEmployee", ex.Message));
                return Ok(result);
            }

        }

        #endregion

        #region Employee By Id 

        [HttpPost]
        [Route("GetEmployeeByID")]
        public async Task<ActionResult<ApiResult>> GetEmployeeByID(SearchEmployeeVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await EmployeeRepository.GetEmployeeByID(input);

                if (spResult != null)
                {

                    if (spResult.Success)
                    {
                        result.Success = true;
                        var itemResult = spResult.Data as EmployeeModel;

                        if (!string.IsNullOrWhiteSpace(itemResult.ProfilePic))
                        {
                            itemResult.ProfilePicFullPath = _amazonS3Service.GetDocumentThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, itemResult.CompanyID, string.Empty, "EMPLOYEE", itemResult.EmployeeID, itemResult.ProfilePic);
                        }
                        result.Data = itemResult;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;

                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmployeeByID", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmployeeByID", ex.Message));

            }

            return Ok(result);
        }
        #endregion


        #region InsertEmployeeWithOtherDetail

        [HttpPost]
        [Route("InsertEmployeeDetail")]
        [RoleCheck(MenuName = Constants.MenuName.EmployeeSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertEmployeeDetail([FromForm] EmployeeViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            StringBuilder errorMessage = new StringBuilder();

            if (input.employeeDocuments != null)
            {
                foreach (var item in input.employeeDocuments)
                {
                    if (item.DocumentFileObj.DocumentFile != null && string.IsNullOrEmpty(item.DocumentNo) ||
                        item.DocumentFileObj.DocumentFile == null && !string.IsNullOrEmpty(item.DocumentNo))
                    {
                        if (string.IsNullOrEmpty(item.DocumentNo))
                        {
                            errorMessage.Append($"{item.DocumentTitle} Reqired Document No <br/><br/>");
                        }

                        if (item.DocumentFileObj.DocumentFile == null && string.IsNullOrEmpty(item.FileName))
                        {
                            errorMessage.Append($"{item.DocumentTitle} Reqired Document File<br/><br/>");
                        }
                    }
                }
            }
            if (errorMessage.Length > 0)
            {
                result.Success = false;
                result.Message = Convert.ToString(errorMessage);
                return Ok(result);
            }

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            string loginUserID = clsCommon.GetLogInUserId(userIdentity);
            string companyID = clsCommon.GetCompanyId(userIdentity);

            #region validation for employee model
            if (string.IsNullOrEmpty(input.employee.CreatedBy))
            {
                input.employee.CreatedBy = loginUserID;
            }

            if (string.IsNullOrEmpty(input.employee.CompanyID))
            {
                input.employee.CreatedBy = companyID;
            }
            #endregion

            #region validation for Address Model 

            if (string.IsNullOrEmpty(input.employeeAddress.CompanyID))
            {
                input.employeeAddress.CompanyID = companyID;
            }
            input.employeeAddress.AssociationID = input.employee.EmployeeID;
            input.employeeAddress.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);
            input.employeeAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.OfficeAddress);
            var spResultInsertAddress = await AddressRepository.InsertAddress(input.employeeAddress);
            if (spResultInsertAddress != null)
            {
                if (!spResultInsertAddress.Success)
                {
                    result.Data = null;
                    result.Message = spResultInsertAddress.Message;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmployeeDetail > InsertAddress", result.Message));
                    return Ok(result);
                }
                if (input.employeeAddress.IsSamePermanentAddress)
                {
                    input.employeeAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.PermenantAddress);
                    var spResultInsertPermanentAddress = await AddressRepository.InsertAddress(input.employeeAddress);
                    if (spResultInsertPermanentAddress != null)
                    {
                        if (!spResultInsertPermanentAddress.Success)
                        {
                            result.Data = null;
                            result.Message = spResultInsertPermanentAddress.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmployeeDetail > InsertAddress", result.Message));
                            return Ok(result);
                        }
                    }
                }
            }
            #endregion

            #region validation for user model
            if (string.IsNullOrEmpty(input.userModel.CreatedBy))
            {
                input.userModel.CreatedBy = loginUserID;
            }

            if (string.IsNullOrEmpty(input.userModel.CompanyID))
            {
                input.userModel.CompanyID = companyID;
            }

            #endregion
            string statusTerm = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
            input.employee.Status_Term = statusTerm;

            if (input.employee.ProfilePicImg != null)
            {
                input.employee.ProfilePic = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input.employee.ProfilePicImg.ContentDisposition).FileName.Trim('"'));
            } 

            var spResult = await EmployeeRepository.InsertEmployeeDetail(input);

            if (spResult != null)
            {
                if (spResult.Success)
                {
                    input.employee.EmployeeID = spResult.Data;
                    result.Data = input.employee.EmployeeID;
                    result.Message = Constants.EmployeeMessage.EmployeeInsertSuccess;

                    #region Save Profile Image

                    if (input.employee.ProfilePicImg != null)
                    {
                        var response = _amazonS3Service.UploadDocumentAsync(input.employee.ProfilePicImg, _documentUploadPathConfiguration.BaseBucket, input.employee.CompanyID, string.Empty, "EMPLOYEE", input.employee.EmployeeID, input.employee.ProfilePic);
                        var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(input.employee.ProfilePicImg, _documentUploadPathConfiguration.BaseBucket, input.employee.CompanyID, string.Empty, "EMPLOYEE", input.employee.EmployeeID, input.employee.ProfilePic);
                    }

                    #endregion Save Profile Image

                    #region document upload for employee

                    if (input.employeeDocuments != null)
                    {
                        // apply for insert document 
                        var insertDocument = input.employeeDocuments.Where(c => c.DocumentFileObj.DocumentFile != null && !string.IsNullOrEmpty(c.DocumentNo) && string.IsNullOrEmpty(c.DocumentID)).ToList() as List<DocumentModel>;
                        if (insertDocument.Count > 0)
                        {
                            string associationTypeTerm = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);
                            string associationID = spResult.Data;

                            insertDocument.ForEach(c =>
                            {
                                c.Status_Term = statusTerm;
                                c.CompanyID = input.employee.CompanyID;
                                c.AssociationType_Term = associationTypeTerm;
                                c.AssociattionID = associationID;
                                c.EmployeeID = associationID;
                            });

                            var spResultInsertDocument = _documentController.InsertDocument(insertDocument).Result.Value as ApiResult;

                            if (spResultInsertDocument != null)
                            {
                                if (!spResultInsertDocument.Success)
                                {
                                    result.Data = null;
                                    result.Message = spResultInsertDocument.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmployeeDetail > InsertDocument", spResultInsertDocument.Message));
                                }
                            }
                        }
                    }
                    #endregion
                    result.Success = true;
                    result.Data = spResult.Data;

                }
                else
                {
                    result.Success = false;
                    result.Message = spResult.Message;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmployeeDetail", spResult.Message));
                }
            }
            return result;
        }

        #endregion

        #region UpdateEmployeeDetail

        [HttpPost]
        [Route("UpdateEmployeeDetail")]
        [RoleCheck(MenuName = Constants.MenuName.EmployeeSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateEmployeeDetail([FromForm] EmployeeViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.InternalServerError
            };

            StringBuilder errorMessage = new StringBuilder();

            if (input.employeeDocuments != null)
            {
                foreach (var item in input.employeeDocuments)
                {
                    if (item.DocumentFileObj.DocumentFile != null && string.IsNullOrEmpty(item.DocumentNo) ||
                        item.DocumentFileObj.DocumentFile == null && !string.IsNullOrEmpty(item.DocumentNo))
                    {
                        if (string.IsNullOrEmpty(item.DocumentNo))
                        {
                            errorMessage.Append($"{item.DocumentTitle} Reqired Document No <br/><br/>");
                        }

                        if (item.DocumentFileObj.DocumentFile == null && string.IsNullOrEmpty(item.FileName))
                        {
                            errorMessage.Append($"{item.DocumentTitle} Reqired Document File<br/><br/>");
                        }
                    }
                }
            }

            if (string.IsNullOrEmpty(input.employee.EmployeeID))
            {
                errorMessage.Append($"Employee Id is {input.employee.EmployeeID} Reqired <br/><br/>");
            }

            if (errorMessage.Length > 0)
            {
                result.Success = false;
                result.Message = Convert.ToString(errorMessage);
                return Ok(result);
            }

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            string loginUserID = clsCommon.GetLogInUserId(userIdentity);
            string companyID = clsCommon.GetCompanyId(userIdentity);

            #region validation for employee model
            if (string.IsNullOrEmpty(input.employee.CreatedBy))
            {
                input.employee.CreatedBy = loginUserID;
            }
            if (string.IsNullOrEmpty(input.employee.UpdatedBy))
            {
                input.employee.UpdatedBy = loginUserID;
            }
            if (string.IsNullOrEmpty(input.employee.CompanyID))
            {
                input.employee.CreatedBy = companyID;
            }
            #endregion

            #region validation for user model
            if (string.IsNullOrEmpty(input.userModel.CreatedBy))
            {
                input.userModel.CreatedBy = loginUserID;
            }
            if (string.IsNullOrEmpty(input.userModel.UpdatedBy))
            {
                input.userModel.UpdatedBy = loginUserID;
            }
            if (string.IsNullOrEmpty(input.userModel.CompanyID))
            {
                input.userModel.CompanyID = companyID;
            }

            #endregion

            string oldEmployeeProfilePic = input.employee.ProfilePic;
            if (input.employee.ProfilePicImg != null)
            {
                input.employee.ProfilePic = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input.employee.ProfilePicImg.ContentDisposition).FileName.Trim('"'));
            }
             
            var spResult = await EmployeeRepository.UpdateEmployeeDetail(input);

            if (spResult != null)
            {
                if (spResult.Success)
                {
                    #region Save ProfilePic Picture

                    if (input.employee.ProfilePicImg != null)
                    {
                        var response = _amazonS3Service.UploadDocumentAsync(input.employee.ProfilePicImg, _documentUploadPathConfiguration.BaseBucket, input.employee.CompanyID, string.Empty, "EMPLOYEE", input.employee.EmployeeID, input.employee.ProfilePic);
                        var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(input.employee.ProfilePicImg, _documentUploadPathConfiguration.BaseBucket, input.employee.CompanyID, string.Empty, "EMPLOYEE", input.employee.EmployeeID, input.employee.ProfilePic);
                    }
                    #endregion

                    #region Delete Employee Old Profile Picture
                    if (!string.IsNullOrEmpty(oldEmployeeProfilePic) && input.employee.ProfilePicImg != null)
                    {
                        var deleteItemProfile = await _amazonS3Service.DeleteUploadDocumentAsync(_documentUploadPathConfiguration.BaseBucket, input.employee.CompanyID, string.Empty, "EMPLOYEE", input.employee.EmployeeID, oldEmployeeProfilePic, true);
                    }
                    #endregion old image delete and new add image 

                    #region validation for Address Model 

                    if (!string.IsNullOrEmpty(input.employeeAddress.CompanyID))
                    {
                        input.employeeAddress.CompanyID = companyID;

                        string statusTerm = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                        if (string.IsNullOrEmpty(input.employeeAddress.AddressID))
                        {
                            input.employeeAddress.AssociationID = input.employee.EmployeeID;
                            input.employeeAddress.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);
                            input.employeeAddress.CompanyID = input.employee.CompanyID;
                            input.employeeAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.OfficeAddress);
                            var spResultInsertAddress = await AddressRepository.InsertAddress(input.employeeAddress);
                            if (spResultInsertAddress != null)
                            {
                                if (!spResultInsertAddress.Success)
                                {
                                    result.Data = null;
                                    result.Message = spResultInsertAddress.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmployeeDetail > InsertAddress", result.Message));
                                    return Ok(result);
                                }
                                if (input.employeeAddress.IsSamePermanentAddress)
                                {
                                    input.employeeAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.PermenantAddress);
                                    var spResultInsertPermanentAddress = await AddressRepository.InsertAddress(input.employeeAddress);
                                    if (spResultInsertPermanentAddress != null)
                                    {
                                        if (!spResultInsertPermanentAddress.Success)
                                        {
                                            result.Data = null;
                                            result.Message = spResultInsertPermanentAddress.Message;
                                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmployeeDetail > InsertAddress", result.Message));
                                            return Ok(result);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            var spResultUpdateAddress = await AddressRepository.UpdateAddress(input.employeeAddress);
                            if (spResultUpdateAddress != null)
                            {
                                if (!spResultUpdateAddress.Success)
                                {
                                    result.Data = null;
                                    result.Message = spResultUpdateAddress.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmployeeDetail > UpdateAddress", result.Message));
                                    return Ok(result);
                                }
                            }
                        }
                    }

                    #endregion

                    #region Employee Document
                    if (input.employeeDocuments != null)
                    {
                        // apply for insert document 
                        var insertDocument = input.employeeDocuments.Where(c => c.DocumentFileObj.DocumentFile != null && !string.IsNullOrEmpty(c.DocumentNo) && string.IsNullOrEmpty(c.DocumentID)).ToList() as List<DocumentModel>;
                        if (insertDocument.Count > 0)
                        {
                            foreach (var item in insertDocument)
                            {
                                item.EmployeeID = input.employee.EmployeeID;
                                item.AssociattionID = input.employee.EmployeeID;
                            }
                            var spResultInsertDocument = _documentController.InsertDocument(insertDocument).Result.Value as ApiResult;

                            if (spResultInsertDocument != null)
                            {
                                if (!spResultInsertDocument.Success)
                                {
                                    result.Data = null;
                                    result.Message = spResultInsertDocument.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmployeeDetail > InsertDocument", spResultInsertDocument.Message));
                                }
                            }
                        }
                        /// update document
                        var updateDocument = input.employeeDocuments.Where(c => !string.IsNullOrEmpty(c.DocumentID) && !string.IsNullOrEmpty(c.DocumentNo)).ToList() as List<DocumentModel>;
                        if (updateDocument.Count > 0)
                        {
                            var spResultUpdateDocument = _documentController.UpdateDocument(updateDocument).Result.Value as ApiResult;

                            if (spResultUpdateDocument != null)
                            {
                                if (!spResultUpdateDocument.Success)
                                {
                                    result.Data = null;
                                    result.Message = spResultUpdateDocument.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmployeeDetail > UpdateDocument", result.Message));
                                }
                            }
                        }
                    }
                    #endregion employee Document 

                    result.Success = true;
                    result.Data = spResult.Data;
                    result.Message = Constants.EmployeeMessage.EmployeeUpdateSuccess;
                }
                else
                {
                    result.Success = false;
                    result.Message = spResult.Message;
                    result.StatusValueCode = spResult.StatusValueCode;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmployeeDetail", spResult.Message));
                }
            }
            return result;
        }

        #endregion

        #region Employee List Dropdown

        [HttpPost]
        [Route("GetEmployeeListDDL")]

        public async Task<ActionResult<ApiResult>> GetEmployeeListDDL(SearchEmployeeVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await EmployeeRepository.GetEmployeeList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<EmployeeModel>() : spResult.Data as List<EmployeeModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmployeeList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmployeeList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Private Methods

        private string SaveEmployeeImageWithThumbnail(IFormFile file, string companyID, string employeeID, string fileName, int width = 0, int height = 0)
        {
            string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot

            var folderName = Path.Combine("Upload", companyID, "Employee", employeeID);

            var pathToSave = Path.Combine(webRootPath, folderName);

            if (file.Length > 0)
            {
                if (!Directory.Exists(pathToSave))
                {
                    Directory.CreateDirectory(pathToSave);
                }

                var fullPath = Path.Combine(pathToSave, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);

                    #region Create Thumbnail

                    if (width > 0 && height > 0)
                    {
                        var thumbFolderName = Path.Combine("Upload", companyID, "Employee", employeeID, "thumb");

                        var thumbFolderPathToSave = Path.Combine(webRootPath, thumbFolderName);

                        if (!Directory.Exists(thumbFolderPathToSave))
                        {
                            Directory.CreateDirectory(thumbFolderPathToSave);
                        }

                        var thumbImageFullPath = Path.Combine(thumbFolderPathToSave, fileName);

                        //Generate Thumb Image
                        clsCommon.GenerateThumbImage(width, height, stream, thumbImageFullPath);
                    }

                    #endregion Create Thumbnail
                }
            }


            return fileName;
        }

        #endregion


    }
}
